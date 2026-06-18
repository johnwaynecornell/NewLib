namespace Lightning.Tests;
// C#
using Xunit;

public class QuickListCursorTests
{
    [Fact]
    public void Push_Forward_InsertsAtBackward_AndBecomesNextPop()
    {
        var list = new Lightning.QuickList<int>(new[] { 1, 2, 3 });
        var cursor = list.NewCursor(Lightning.QuickList<int>.Cursor.Direction.forward);

        // Start at Head: value 1
        Assert.Equal(1, cursor.Value);

        // Push 99 so that it will be popped next when moving forward
        cursor.Push(99);

        // Cursor is now at 99, which should be just before 1 in forward order.
        Assert.Equal(99, cursor.Value);
        Assert.Equal(1, cursor.Forward.Value); // 99 -> 1

        // Pop should remove 99 and move to 1
        var popped = cursor.Pop();
        Assert.Equal(99, popped);
        Assert.Equal(1, cursor.Value);
    }

    [Fact]
    public void Push_Backward_InsertsAtForward_AndBecomesNextPop()
    {
        var list = new Lightning.QuickList<int>(new[] { 1, 2, 3 });
        var cursor = list.NewCursor(Lightning.QuickList<int>.Cursor.Direction.backward);

        // In backward mode, starting node is Tail: value 3
        Assert.Equal(3, cursor.Value);

        cursor.Push(99);

        // Cursor is now at 99, which should be just after 3 in backward traversal
        Assert.Equal(99, cursor.Value);
        Assert.Equal(3, cursor.Forward.Value); // in backward mode, Forward = Prev/Next swapped

        var popped = cursor.Pop();
        Assert.Equal(99, popped);
        Assert.Equal(3, cursor.Value);
    }

    [Fact]
    public void Push_WhenCursorAtEndForward_AppendsAfterTail()
    {
        var list = new Lightning.QuickList<int>(new[] { 1, 2 });
        var cursor = list.NewCursor(Lightning.QuickList<int>.Cursor.Direction.forward);

        // Walk to end
        while (cursor.Advance())
        {
        }

        Assert.True(cursor.IsEnd);

        cursor.Push(42);

        Assert.False(cursor.IsEnd);
        Assert.Equal(42, cursor.Value);
        Assert.Equal(42, list.Tail.Value);
    }

    [Fact]
    public void Push_WhenListEmpty_CreatesFirstNode()
    {
        var list = new Lightning.QuickList<int>();
        var cursor = list.NewCursor(Lightning.QuickList<int>.Cursor.Direction.forward);

        Assert.True(list.Empty);
        Assert.True(cursor.IsEnd);

        cursor.Push(7);

        Assert.False(list.Empty);
        Assert.Equal(7, list.Head.Value);
        Assert.Equal(7, list.Tail.Value);
        Assert.Equal(7, cursor.Value);
    }

    [Fact]
    public void Push_WhenCursorAtEndBackward_InsertsBeforeHead()
    {
        var list = new Lightning.QuickList<int>(new[] { 1, 2 });
        var cursor = list.NewCursor(Lightning.QuickList<int>.Cursor.Direction.backward);

        // Walk to end in backward direction
        while (cursor.Advance())
        {
        }

        Assert.True(cursor.IsEnd);

        cursor.Push(42);

        Assert.False(cursor.IsEnd);
        Assert.Equal(42, cursor.Value);
        Assert.Equal(42, list.Head.Value);
    }

    [Fact]
    public void Multiple_Pushes_StackUp_AsNextPops()
    {
        var list = new Lightning.QuickList<int>(new[] { 1, 2, 3 });
        var cursor = list.NewCursor(Lightning.QuickList<int>.Cursor.Direction.forward);

        Assert.Equal(1, cursor.Value);

        cursor.Push(10); // list: 10,1,2,3 (cursor at 10)
        cursor.Push(20); // list: 20,10,1,2,3 (cursor at 20)

        Assert.Equal(20, cursor.Pop()); // now at 10
        Assert.Equal(10, cursor.Pop()); // now at 1
        Assert.Equal(1, cursor.Value);
    }

    /// <summary>
    /// Asserts that a <see cref="Lightning.QuickList{T}"/> contains the expected values
    /// when viewed in logical order.
    /// </summary>
    /// <remarks>
    /// <para>
    /// The <paramref name="expected"/> sequence is always specified in logical order
    /// (1, 2, 3, 4, ...). When <paramref name="isForward"/> is <c>true</c>, the list
    /// is expected to be physically stored in that order. When <paramref name="isForward"/>
    /// is <c>false</c>, the list is expected to be physically stored in the reverse order,
    /// but still represent the same logical sequence when traversed via a cursor using
    /// the appropriate <see cref="Lightning.QuickList{T}.Cursor.Direction"/>.
    /// </para>
    /// </remarks>
    private static void AssertListContents<T>(Lightning.QuickList<T> list, bool isForward, params T[] expected)
    {
        // Materialize QuickList<T> to an array via its enumerator
        var actual = list.ToArray();
        Assert.Equal(expected.Length, actual.Length);

        if (isForward)
        {
            for (int i = 0; i < actual.Length; i++)
            {
                Assert.Equal(expected[i], actual[i]);
            }
        }
        else
        {
            int exp = actual.Length - 1;
            for (int i = 0; i < actual.Length; i++)
            {
                Assert.Equal(expected[exp--], actual[i]);
            }
        }
    }

        /// <summary>
    /// Verifies that advancing onto a value, performing complex push/pop manipulations,
    /// and then popping removes the value the cursor originally advanced onto,
    /// in both traversal directions.
    /// </summary>
    /// <remarks>
    /// <para>
    /// This test runs twice: once with a forward cursor over a list constructed as
    /// <c>[1, 2, 3, 4]</c>, and once with a backward cursor over a list constructed as
    /// <c>[4, 3, 2, 1]</c>. In both cases, the logical sequence is treated as
    /// <c>1, 2, 3, 4</c>.
    /// </para>
    /// <para>
    /// The test exercises:
    /// </para>
    /// <list type="bullet">
    ///   <item><description><see cref="Lightning.QuickList{T}.Cursor.Advance"/> and <see cref="Lightning.QuickList{T}.Cursor.Retreat"/></description></item>
    ///   <item><description><see cref="Lightning.QuickList{T}.Cursor.Push(T)"/> for inserting values around the cursor</description></item>
    ///   <item><description><see cref="Lightning.QuickList{T}.Cursor.Pop()"/> for removing the current node and advancing</description></item>
    /// </list>
    /// <para>
    /// After a series of pushes and pops, the test confirms:
    /// </para>
    /// <list type="bullet">
    ///   <item><description>The list contents match the expected logical sequence at each step.</description></item>
    ///   <item><description>The value the cursor originally advanced onto (<c>2</c>) is eventually removed by <c>Pop()</c>.</description></item>
    ///   <item><description>The cursor ends at the correct logical successor (<c>3</c>).</description></item>
    ///   <item><description>Then we verify and remove the advanced over value (<c>1</c>) landing back on (<c>3</c>).</description></item>
    /// </list>
    /// </remarks>
    [Theory]
    [InlineData(true)]   // forward traversal
    [InlineData(false)]  // backward traversal
    public void Advance_WithManipulation_ThenPop_RemovesAdvancedOverValue(bool isForward)
    {
        var ini = new[] { 1, 2, 3, 4 };

        // For backward traversal, build the underlying list in reverse so
        // logical order is still 1,2,3,4 from the cursor's perspective.
        var source = isForward ? ini : ini.Reverse().ToArray();
        var list = new Lightning.QuickList<int>(source);

        var cursor = list.NewCursor(
            isForward
                ? Lightning.QuickList<int>.Cursor.Direction.forward
                : Lightning.QuickList<int>.Cursor.Direction.backward);

        // Initial state: logical [1, 2, 3, 4], cursor at 1
        Assert.Equal(1, cursor.Value);
        AssertListContents(list, isForward, 1, 2, 3, 4);

        // Advance onto 2
        Assert.True(cursor.Advance());
        Assert.Equal(2, cursor.Value);
        AssertListContents(list, isForward, 1, 2, 3, 4);

        // Push 10: logical [1, 10, 2, 3, 4], cursor at 10
        cursor.Push(10);
        Assert.Equal(10, cursor.Value);
        AssertListContents(list, isForward, 1, 10, 2, 3, 4);

        // Move past 10 and push 100, 200 around the cursor:
        // logical [1, 10, 200, 100, 2, 3, 4]
        cursor.Advance();
        cursor.Push(100);
        cursor.Push(200);
        AssertListContents(list, isForward, 1, 10, 200, 100, 2, 3, 4);

        // Pop 200 (cursor now at 100), then pop 100:
        // back to logical [1, 10, 2, 3, 4]
        cursor.Pop();
        Assert.Equal(100, cursor.Value);
        cursor.Pop();
        AssertListContents(list, isForward, 1, 10, 2, 3, 4);

        // Retreat to 10 and push 20 before/after it (depending on direction):
        // logical [1, 20, 10, 2, 3, 4]
        cursor.Retreat();
        cursor.Push(20);
        Assert.Equal(20, cursor.Value);
        AssertListContents(list, isForward, 1, 20, 10, 2, 3, 4);

        // Pop 20 (cursor at 10), then pop 10:
        // back to logical [1, 2, 3, 4], cursor at 2
        Assert.Equal(20, cursor.Pop());
        Assert.Equal(10, cursor.Value);
        AssertListContents(list, isForward, 1, 10, 2, 3, 4);

        Assert.Equal(10, cursor.Pop());
        Assert.Equal(2, cursor.Value);
        AssertListContents(list, isForward, 1, 2, 3, 4);

        // Finally, pop the value we originally advanced onto (2):
        // logical [1, 3, 4], cursor at 3
        var popped = cursor.Pop();
        Assert.Equal(2, popped);
        Assert.Equal(3, cursor.Value);
        AssertListContents(list, isForward, 1, 3, 4);

        cursor.Retreat();
        
        Assert.Equal(1, cursor.Pop());
        
        Assert.Equal(3, cursor.Value);
        AssertListContents(list, isForward, 3, 4);
        
        
    }
}