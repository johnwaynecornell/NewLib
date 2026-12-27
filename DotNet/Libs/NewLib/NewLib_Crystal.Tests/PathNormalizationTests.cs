using NewLib;
using Xunit;

namespace NewLib_Crystal.Tests;

public class PathNormalizationTests
{
    private static Pnt2D_d P(double x,double y) => new(x,y);
    private static void Box(PathAdapter p,double x,double y,double w,double h)
    {
        p.MoveTo(P(x,y));p.LineTo(P(x+w,y));p.LineTo(P(x+w,y+h));
        p.LineTo(P(x,y+h));p.LineTo(P(x,y));
    }
    private static void Equivalent(PathAdapter a,PathAdapter b)
    {
        a.OutputBoundingBox(out var al,out var ah);
        b.OutputBoundingBox(out var bl,out var bh);
        Assert.Equal(al.x,bl.x,9);Assert.Equal(al.y,bl.y,9);
        Assert.Equal(ah.x,bh.x,9);Assert.Equal(ah.y,bh.y,9);
        for(int y=-12;y<40;y+=3)for(int x=-12;x<40;x+=3)
        {
            var d=a.Nearest(P(x,y));var e=b.Nearest(P(x,y));
            Assert.Equal(d.mv,e.mv,8);Assert.Equal(d.i,e.i);
        }
    }

    [Fact]
    public void ResolvePreservesStoredInputAndEvaluatedOutputIncludingCircleAndCursor()
    {
        var path=new PathAdapter{inputMatrix=Mat2D_d.translate(3,-2)};
        path.Line(P(-2,3),P(8,5));
        path.path[0].data=new IntPtr(42);
        path.Circle(P(14,10),-3,true);
        path.MoveTo(P(2,7));
        path.outputMatrix=Mat2D_d.translate(7,4)*Mat2D_d.rotate_xy(.3)*Mat2D_d.scale(-2,3);
        var evaluated=path.Resolve();
        Assert.Equal(Mat2D_d.initIdentity(),evaluated.inputMatrix);
        Assert.Equal(Mat2D_d.initIdentity(),evaluated.outputMatrix);
        Assert.Equal(new IntPtr(42),evaluated.path[0].data);
        Assert.True(evaluated.path[1].invert);
        Assert.NotSame(path.path,evaluated.path);
        Equivalent(path,evaluated);
        Equivalent(evaluated,evaluated.Resolve());
        Pnt2D_d cursor=path.outputMatrix*(Pnt2D_d)path.last;
        evaluated.LineTo(P(99,100));
        Assert.Equal(cursor,evaluated.path[2].A);
        Assert.Equal(P(99,100),evaluated.path[2].B);
        Assert.Equal(2,path.pathIndex);
        path.outputMatrix=Mat2D_d.scale(0,1);
        Equivalent(path,path.Resolve());
    }

    [Fact]
    public void CompleteCurvesCanResolveBeforeOrAfterExpansion()
    {
        var path=new PathAdapter{inputMatrix=Mat2D_d.translate(6,-2)};
        path.Bezier([P(0,0),P(1,20),P(15,-20),P(16,0)]);
        path.outputMatrix=Mat2D_d.translate(2,3)*Mat2D_d.scale(-2,3);
        Assert.False(path.Resolve().IsExpanded);
        Assert.False(Assert.Single(path.Split()).IsExpanded);
        Assert.Throws<InvalidOperationException>(()=>path.Split(0));
        var a=path.Expand(.5).Resolve();var b=path.Resolve().Expand(.5);
        Assert.True(a.IsExpanded);Assert.True(b.IsExpanded);
        Equivalent(a,b);
        var incomplete=new PathAdapter();incomplete.BezierBegin();
        Assert.Throws<InvalidOperationException>(()=>PathAdapter.Join([incomplete,path]));
    }

    [Fact]
    public void JoinDoesNotConnectPathsAndCopiesCompleteRecords()
    {
        var a=new PathAdapter{outputMatrix=Mat2D_d.translate(10,1)};
        a.Line(P(0,0),P(4,0));
        var b=new PathAdapter{inputMatrix=Mat2D_d.scale(2,3),outputMatrix=Mat2D_d.translate(-10,2)};
        b.Bezier([P(0,0),P(1,2),P(3,0)]);
        var combined=PathAdapter.Join([a,b]);
        Assert.Equal(4,combined.pathIndex);Assert.False(combined.IsExpanded);
        Assert.Equal(P(10,1),combined.path[0].A);
        Assert.Equal(P(-10,2),combined.path[1].A);
        Assert.Equal(P(-8,8),combined.path[2].A);
        Assert.Equal(P(-4,2),(Pnt2D_d)combined.last);
        a.ClearPath();b.ClearPath();Assert.Equal(4,combined.pathIndex);
        Assert.Empty(PathAdapter.Join([]).Split());
        var empty=new PathAdapter();empty.MoveTo(P(9,8));
        Assert.Equal(P(9,8),(Pnt2D_d)empty.Resolve().last);
    }

    [Fact]
    public void ExtentThresholdsNestedContoursAndRecomposition()
    {
        var p=new PathAdapter();
        Box(p,0,0,10,10);Box(p,3,3,4,4);Box(p,20,0,8,8);
        p.Line(P(60,0),P(63,2));
        Assert.Equal(3,p.Split(0).Length);
        Assert.Equal(3,p.Split(4.999).Length);
        Assert.Equal(2,p.Split(5).Length);
        Assert.Equal(2,p.Split(5.001).Length);
        Assert.Single(p.Split(30));
        Assert.Single(p.Split(null));
        var regions=p.Split(5);
        Assert.Equal(p.pathIndex,regions.Sum(r=>r.pathIndex));
        foreach(var r in regions)Assert.Single(r.Split(5));
        Equivalent(p,PathAdapter.Join(regions));
        Assert.Equal(regions.Select(r=>r.pathIndex),p.Split(5).Select(r=>r.pathIndex));
        regions[0].path[0].A=P(999,999);
        Assert.Equal(P(0,0),p.path[0].A);
        foreach(double invalid in new[]{-1,double.NaN,double.PositiveInfinity,double.NegativeInfinity})
            Assert.Throws<ArgumentOutOfRangeException>(()=>p.Split(invalid));
    }

    [Fact]
    public void UnionBoundsCanReachPreviouslyNonIntersectingGroups()
    {
        var p=new PathAdapter();
        // The L's union includes the isolated point even though neither line does.
        p.Line(P(8,2),P(9,2));p.Line(P(0,0),P(0,10));p.Line(P(0,10),P(10,10));
        Assert.Single(p.Split(0));
        // Transitive influence and original record order, even with interleaving.
        p.ClearPath();p.Line(P(0,0),P(1,0));p.Line(P(100,0),P(101,0));
        p.Line(P(5,0),P(6,0));p.Line(P(10,0),P(11,0));
        var groups=p.Split(2);
        Assert.Equal(new[]{3,1},groups.Select(g=>g.pathIndex));
        Assert.Equal(P(5,0),groups[0].path[1].A);
        Assert.Equal(P(100,0),groups[1].path[0].A);
        Assert.Equal(4,PathAdapter.Join(groups).pathIndex);
        foreach(var g in groups)Assert.Single(g.Split(2));
    }
    [Fact]
    public void UnresolvedCirclesAndFiniteExtentUseEvaluatedBounds()
    {
        var p=new PathAdapter{outputMatrix=Mat2D_d.translate(3,4)};
        p.Circle(P(0,0),0,false); // legacy effective radius is 5, despite raw r=0
        p.Line(P(10,0),P(11,0));
        var resolved=p.Resolve();
        Assert.Equal(5, resolved.Nearest(P(3,4)).mv,10);
        Assert.Equal(2,p.Split(2.49).Length);
        Assert.Single(p.Split(2.51));
        var a=resolved.ComputeDistances(20,12);
        try
        {
            Lightning._Threading.Batch.batch=new Lightning._Threading.Batch(2);
            var b=PathAdapter.Join(p.Split(2.51)).ComputeDistances(20,12);
            Assert.Equal(a.Cast<double>(),b.Cast<double>());
        }
        finally
        {
            var batch=Lightning._Threading.Batch.batch;
            Lightning._Threading.Batch.batch=null;
            if(batch is not null){batch.Exit();batch.Complete?.Dispose();batch.Initiate.Dispose();}
        }
    }

    [Fact]
    public void IncreasingExtentCannotSeparateExistingGroups()
    {
        var p=new PathAdapter();
        var random=new Random(17);
        for(int i=0;i<80;i++)
        {
            var x=random.Next(0,150);var y=random.Next(0,150);
            p.Line(P(x,y),P(x+random.Next(0,6),y+random.Next(0,6)));
            p.path[i].data=new IntPtr(i+1);
        }
        PathAdapter[] previous=p.Split(0);
        foreach(double extent in new[]{.5,1,2,4,8,16,32})
        {
            var next=p.Split(extent);
            Assert.Equal(p.pathIndex,next.Sum(r=>r.pathIndex));
            var membership=new Dictionary<IntPtr,int>();
            for(int i=0;i<next.Length;i++)
                for(int j=0;j<next[i].pathIndex;j++)membership.Add(next[i].path[j].data,i);
            foreach(var old in previous)
                Assert.Single(old.path.Take(old.pathIndex).Select(e=>membership[e.data]).Distinct());
            for(int i=0;i<next.Length;i++)
            {
                Assert.Single(next[i].Split(extent));
                next[i].OutputBoundingBox(out var a,out var b);
                for(int j=i+1;j<next.Length;j++)
                {
                    next[j].OutputBoundingBox(out var c,out var d);
                    Assert.True(a.x-extent>d.x+extent||c.x-extent>b.x+extent||
                        a.y-extent>d.y+extent||c.y-extent>b.y+extent);
                }
            }
            previous=next;
        }
    }

}
