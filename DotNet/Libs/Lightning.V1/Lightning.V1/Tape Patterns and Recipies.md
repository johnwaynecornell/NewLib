# 🎼 **Tape Patterns & Recipes**

_Practical execution patterns for Tape-based computation_

Tape is small, but its expressive power is enormous.  
This guide collects the core “idioms” — the patterns you will use over and over in Sigma transforms, emit passes, IR construction, and symbolic workflows.

Each pattern is shown with:

*   A description

*   Why/when to use it

*   A minimal code sample

*   Notes and variations


Let’s begin.

# 📘 **1\. Single-Phase Step (the basic building block)**

### **Pattern**

A pure step that does work once and advances.

### **Use When**

You want a simple, readable instruction with no phases and no tape mutation.

### **Recipe**

```
sealed class LogStep : Tape.IStep<Ctx>
{
    readonly string msg;
    public LogStep(string m) => msg = m;

    public bool Execute(Tape<Ctx> tape, Ctx ctx)
    {
        ctx.Log(msg);
        return true;  // advance to next step
    }
}
```

### **Notes**

*   The “hello world” of Tape.

*   Ideal for preprocessing, tracing, validation, linear passes.


# 📘 **2\. Self-Consuming Step (PopSelf)**

### **Pattern**

A step that does work and then removes itself.

### **Use When**

The step should not advance the cursor, but should disappear after completing its task.

### **Recipe**

```
sealed class PopSelfStep : Tape.IStep<Ctx>
{
    public bool Execute(Tape<Ctx> tape, Ctx ctx)
    {
        ctx.Log("pop-self");
        tape.Remove(this);   // cursor moves to successor
        return false; // cursor position already updated
    }
}
```

### **Notes**

*   The canonical cleanup pattern.

*   Useful for schedulers, patchers, event-like steps.


# 📘 **3\. Pushing Sub-Steps (children)**

### **Pattern**

A parent step schedules child steps _ahead_ of itself so that they run first.

### **Use When**

You want:

*   bottom-up walks

*   pre-order / post-order passes

*   hierarchical sequencing

*   multi-phase execution


### **Recipe**

```
sealed class Parent : Tape.IStep<Ctx>
{
    bool phaseDone;

    public bool Execute(Tape<Ctx> tape, Ctx ctx)
    {
        if (!phaseDone)
        {
            ctx.Log("parent-start");
            tape.Push(new Child("A"));
            tape.Push(new Child("B"));
            phaseDone = true;
            return false; // stay; children will run next
        }

        ctx.Log("parent-end");
        tape.Remove(this);
        return false;
    }
}
```

### **Flow**

```
parent-start
child-B
child-A
parent-end
```

### **Notes**

*   The parent naturally resumes when children finish.

*   Extremely powerful for symbolic transforms.


# 📘 **4\. Two-Phase Step (explicit phases)**

### **Pattern**

A step splits its logic into two clean phases.

### **Use When**

You want a clear, structured before/after — similar to a visitor’s “enter” and “exit” callbacks.

### **Recipe**

```
sealed class TwoPhase : Tape.IStep<Ctx>
{
    bool entered = false;

    public bool Execute(Tape<Ctx> tape, Ctx ctx)
    {
        if (!entered)
        {
            ctx.Log("enter");
            entered = true;
            return false;
        }

        ctx.Log("exit");
        tape.Remove(this);
        return false;
    }
}
```

### **Notes**

*   Good for bracketed constructs (scopes, blocks, labels).


# 📘 **5\. Coroutine Step (EnumeratorStep)**

### **Pattern**

A step implements a small coroutine via an iterator.

### **Use When**

*   You need multi-phase logic with local state

*   You want to avoid explicit phase flags

*   You want clear, linear reasoning inside the step


### **Recipe**

```
private IEnumerable<bool> Emit( Tape<Ctx> tape, Ctx ctx )
{
    ctx.Log("phase 0");
    yield return false;

    ctx.Log("phase 1");
    yield return false;

    ctx.Log("phase 2");
    tape.Remove(this);   // self-consume
    yield break;
}

tape.AppendAtEnd(new EnumeratorStep<Ctx>((t,c) => Emit(t,c)));
```

### **Notes**

*   Best for emitters, IR builders, complex symbolic transforms.

*   Each `yield return` produces a Tape iteration.


# 📘 **6\. Push–Execute–Pop (sandwich pattern)**

### **Pattern**

Used when a step wants to wrap child execution with setup/teardown.

### **Use When**

Implementing:

*   “around” phases

*   open–children–close constructs

*   structural transforms


### **Recipe**

```
sealed class Sandwich : Tape.IStep<Ctx>
{
    bool opened = false;

    public bool Execute(Tape<Ctx> tape, Ctx ctx)
    {
        if (!opened)
        {
            ctx.Log("open");
            tape.Push(new CloseStep());
            tape.Push(new BodyStep());
            opened = true;
            return false;
        }

        ctx.Log("close");
        tape.Remove(this);
        return false;
    }
}
```

### **Notes**

Tape makes this pattern natural and clean.

# 📘 **7\. State Machines on Tape (micro-automata)**

### **Pattern**

A step encodes internal state and advances through it incrementally.

### **Use When**

*   Multi-step algorithms

*   Partial evaluation

*   Look-ahead / look-behind logic

*   Progressive emit passes


### **Recipe**

```
sealed class Counter : Tape.IStep<Ctx>
{
    int count = 0;

    public bool Execute(Tape<Ctx> tape, Ctx ctx)
    {
        ctx.Log($"count = {count++}");
        if (count < 3) return false;

        tape.Remove(this);
        return false;
    }
}
```

### **Notes**

This replaces recursive descent in many cases.

# 📘 **8\. Post-Order Traversal**

### **Pattern**

Schedule children _before_ parent but consume parent last.

### **Use When**

You want a classic post-order walk:

```
(left subtree) → (right subtree) → (node)
```

### **Recipe**

```
sealed class NodePre : Tape.IStep<Ctx>
{
    readonly Node node;
    public NodePre(Node n) => node = n;

    public bool Execute(Tape<Ctx> tape, Ctx ctx)
    {
        // 1. Remove this NodePre from the tape first
        tape.Remove(this);  // cursor now at the successor (whatever was after this node)

        // 2. Schedule post + children *before* the successor.
        //    Push NodePost last so it runs after all children.
        tape.Push(new NodePost(node));

        foreach (var child in node.Children.Reverse())
            tape.Push(new NodePre(child));

        // 3. Orientation is already correct; no auto-advance
        return false;
    }
}

sealed class NodePost : Tape.IStep<Ctx>
{
    readonly Node node;
    public NodePost(Node n) => node = n;

    public bool Execute(Tape<Ctx> tape, Ctx ctx)
    {
        ctx.Log($"visit {node.Name}");
        tape.Remove(this);   // consume this NodePost
        return false;
    }
}

```

### **Notes**

Tape handles tree walks beautifully without recursion.

# 📘 **9\. Backpatching & Deferred Work**

### **Pattern**

Emit a placeholder, push a future step to fill it in later.

### **Use When**

Doing:

*   SSA fixups

*   Jump target backpatching

*   Symbol resolution

*   Post-transform annotations


### **Recipe**

```
sealed class EmitLabel : Tape.IStep<Ctx>
{
    public bool Execute(Tape<Ctx> tape, Ctx ctx)
    {
        var placeholder = ctx.EmitPlaceholder();

        tape.Push(new PatchStep(placeholder));
        tape.Push(new EmitBodyStep());

        tape.Remove(this);
        return false;
    }
}
```

### **Notes**

Tape mirrors the semantics of LLVM’s late patching and bytecode compilers.

# 📘 **10\. Composite Pipelines (scheduled passes)**

### **Pattern**

Build a Tape out of multiple phases or passes, then let them intermix naturally.

### **Use When**

Your language has:

*   Transform → Resolve → Type → Emit

*   Macro expansion

*   Multi-pass optimizations

*   Sigma’s constructor transform phases


### **Recipe**

```
tape.AppendAtEnd(new ParsePass());
tape.AppendAtEnd(new TransformPass());
tape.AppendAtEnd(new TypePass());
tape.AppendAtEnd(new EmitPass());

tape.Run(context);
```

### **Notes**

Tape gives you a _single, uniform execution protocol_ across all stages.

# 📘 **11\. TapeWatch Integration (debugging pattern)**

### **Pattern**

Temporarily enable step-level tracing.

### **Use When**

Debugging:

*   ordering

*   mutation

*   recursion

*   multi-phase behavior

*   stuck steps


### **Recipe**

```
using(new Tape.Watch<Ctx>(tape, msg => Console.WriteLine(msg)))
{
    tape.Run(ctx);
}
```

### **Notes**

TapeWatch is the equivalent of EvalWatch for executors.

# 📘 **12\. Combined Example — Parent + Coroutine + Backpatch**

### **Pattern**

A sophisticated pattern used in real compilers.

### **Recipe**

```
sealed class IfEmitter : Tape.IStep<Ctx>
{
    bool opened;

    public bool Execute(Tape<Ctx> tape, Ctx ctx)
    {
        if (!opened)
        {
            var end = ctx.ReserveLabel();

            tape.Push(new PatchLabel(end));
            tape.Push(new EnumeratorStep<Ctx>((t,c)=>EmitElse(t,c)));
            tape.Push(new EnumeratorStep<Ctx>((t,c)=>EmitThen(t,c)));
            tape.Push(new EmitConditionStep(end));

            opened = true;
            return false;
        }

        tape.Remove(this);
        return false;
    }
}
```

### **Notes**

This is close to what you’ll use for Sigma’s emitter.

Tape patterns compose _beautifully_.

# 🧠 **Tape Philosophy (why this works so well)**

Tape is:

*   Deterministic

*   Cursor-driven

*   Explicitly mutable

*   Designed for multi-phase logic

*   Recursion-free

*   Debuggable

*   Linear in structure, hierarchical in behavior


This makes it the ideal foundation for symbolic languages like Sigma where:

*   Meaning unfolds in stages

*   Context matters

*   Structures are transformed multiple times

*   Order of operations is not purely trees


Tape gives you **procedural clarity** without sacrificing **expressive power**.