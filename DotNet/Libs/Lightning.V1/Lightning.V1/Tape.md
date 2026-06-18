📜 **Tape: A Mutable, Cursor-Driven Execution Substrate**
=========================================================

_(High-level overview with technical clarity)_

**1\. What Tape _is_**
----------------------

**Tape** is a lightweight, deterministic execution engine built around the idea of a _mutable list of executable steps_ with a _movable cursor_.  
Each step knows how to run itself, and each step can **mutate** the tape while it runs:

*   Push new steps ahead of the cursor

*   Pop (consume) itself or other steps

*   Replace steps

*   Defer work

*   Restart itself

*   Yield control to children

*   Resume later


Tape is not:

*   A call stack

*   A queue

*   A coroutine framework

*   A visitor pattern

*   An interpreter loop


Tape is closer to a **structured execution ribbon** where _logic defines the landscape_, and the tape itself bends to represent the evolving computation.

A Tape is simply:

    [Step0] [Step1] [Step2] ... [StepN]
                ↑
             Cursor


Executing the tape is moving the cursor forward while steps _reconfigure_ the ribbon under your feet.

This model is extraordinarily expressive — and surprisingly simple.

**2\. The Step Contract: IStep<TContext>**
------------------------------------------

All steps implement:

    public interface IStep<TContext>
    {
        bool Execute(Tape<TContext> tape, TContext context);
    }


The semantics:

*   `Execute` is allowed to **mutate the tape** (push/pop steps).

*   `true` = “After executing me, advance the cursor.”

*   `false` = “Stay on the same cursor index (unless I popped myself).”


This tiny contract gives you everything you need to model:

*   Multi-phase execution

*   Coroutines

*   AST walks

*   Emit passes

*   Scheduling and re-scheduling work

*   Recursive behaviors without recursion

*   Backpatching logic

*   Interpreter loops

*   Continuations

*   Mini-state-machines

*   Human-readable execution flows


Tape is small, but not small-minded.

**3\. Execution Model**
-----------------------

### **Simplified execution loop**

    while (!IsEnd)
    {
        var step = Current;
        bool advance = step.Execute(this, context);
    
        if (advance && !IsEnd)
            _cursor.Advance();
    }


### **But because steps can mutate the tape:**

`Pop()` moves the cursor to the logical successor.  
`Push(step)` inserts a new step _in front of the cursor_.  
`Replace(step)` swaps the current step for a new one.  
A coroutine step may yield multiple internal phases.  
A multi-pass emitter may push sub-steps recursively.  
A transform visitor may fan out children then return for post-processing.

Tape itself is agnostic — it only cares about the contract.

This makes Tape ideal for symbolic languages (like Sigma) where:

*   construction

*   transformation

*   analysis

*   emit

*   optimization

*   normalization


…often occur in **multiple phases**, not a single walk.

Tape is the most flexible execution substrate you’ve ever written.

**4\. Multi-Phase Steps (Coroutines)**
--------------------------------------

This is where Tape becomes genuinely powerful.

### **EnumeratorStep**

Tape supports coroutine-like steps via:

    new EnumeratorStep<TContext>((tape, context) => MyIterator(tape, context));


Inside the iterator:

    yield return false; // stay 
    yield return false; // stay again
    tape.Remove(this);         // consume self
    yield break;        // finished


This lets a step express:

*   Phase 1: discover structure

*   Phase 2: push substeps

*   Phase 3: wait for children to finish

*   Phase 4: finalize state

*   Phase 5: consume itself


…using readable code and without storing ad-hoc step state structures.

This is ideal for:

*   AST node processing

*   Emit passes

*   Optimizer blocks

*   IR construction

*   Complex control-flow (if/while/switch)

*   Backpatching

*   Multi-phase symbolic transforms


Every Sigma backend will eventually use this pattern.

**5\. Sub-Steps (Nested Execution)**
------------------------------------

A parent step may push children in front of itself:

    tape.Push(new ChildStep());
    tape.Push(new ChildStep());
    return false;


Tape then runs:

    child-1 → child-2 → parent-phase-2


The parent naturally resumes after children because it never advanced before pushing them.

This results in a beautiful, clean execution flow:

*   No recursion

*   No explicit stacks

*   No reentrant emitters

*   Deterministic

*   Step-oriented rather than call-oriented


Tape is _recursive structure encoded linearly_.

**6\. TapeWatch — Transparent Execution Tracing**
-------------------------------------------------

Tape includes a low-level monitoring tool:

    using(new Tape.Watch(tape, line => Log(line)))
    {
        tape.Run(context);
    }


TapeWatch emits:

    Before #3: StepName
    After  #3: StepName


This lets you debug:

*   ordering

*   mutation

*   phase transitions

*   recursive scheduling

*   iterators

*   push/pop interactions


TapeWatch is the **EvalWatch of Tape**, and it's essential for developing Sigma backends and transforms.

**7\. Why Tape Matters**
------------------------

Tape gives you:

### ✔ Deterministic multi-phase execution

### ✔ A way to express complex logic without recursion

### ✔ The ability to generate and schedule work dynamically

### ✔ A uniform language to encode emit passes, IR passes, macro passes

### ✔ A foundation for symbolic transformations

### ✔ A debugger-visible execution trace

### ✔ Zero magic — everything is explicit

Tape is the missing link between:

*   **AST structure**

*   **symbolic transforms**

*   **compiler logic**

*   **execution pipelines**


In the AMF/Sigma architecture, Tape becomes:

The universal executor for everything that is not pure evaluation parsing → symbolic transforms → emit → type inference → macro expansion → IR → optimization → codegen

All of these are “step machines,” and Tape is a step machine done right.

**8\. Why Tape Fits Sigma**
---------------------------

Sigma expressions already rely on:

*   Multi-phase reconstitution

*   Structure + Meta + Resolve

*   Symbolic walk patterns

*   Re-entrant transformations

*   Backwards code emission

*   Context-bound evaluation

*   Mutating states through passes


Tape provides a **clean, expressive infrastructure** that:

### \- Avoids duplicated machinery (stack, transforms, walkers)

### \- Eliminates recursive complexity

### \- Makes transforms more readable

### \- Makes execution deterministic

### \- Makes debugging beautiful

### \- Matches Sigma’s symbolic nature perfectly

Tape is not just a utility — it becomes a sigma-native execution protocol.

🎯 Final Summary
================

**Tape** is:

*   A linear, cursor-driven execution system.

*   Mutable at runtime.

*   Step-oriented, not call-oriented.

*   Coroutine-capable.

*   Multi-phase friendly.

*   Perfect for symbolic languages.

*   Already rigorously tested.

*   Fully compatible with EvalWatch-style tracing.

*   A future foundation of the Sigma emitter, macro system, and IR builder.


When Sigma grows, Tape is where its “backend reasoning” will live.