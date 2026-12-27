using Lightning;
using NewLib;
using Xunit;

namespace NewLib_Crystal.Tests;

public class AdaptiveExpansionTests
{
    private static Pnt2D_d P(double x,double y)=>new(x,y);
    private static PathAdapter Curve(params Pnt2D_d[] points)
    {
        var path=new PathAdapter();path.Bezier(points);return path;
    }

    [Fact]
    public void IndependentLengthConstraintDoesNotSubdivideExistingLine()
    {
        var path=Curve(P(0,0),P(20,0),P(120,0));
        path.Line(P(150,0),P(350,0));
        path.Circle(P(400,0),5,false);
        var legacy=path.Expand(.8);
        var equivalent=path.Expand(.8,.8);
        Assert.Equal(legacy.path.Take(legacy.pathIndex),equivalent.path.Take(equivalent.pathIndex));
        var adaptive=path.Expand(.8,null);
        Assert.Equal(3,adaptive.pathIndex);
        Assert.Equal(P(0,0),adaptive.path[0].A);Assert.Equal(P(120,0),adaptive.path[0].B);
        Assert.Equal(P(350,0),adaptive.path[1].B);
        Assert.Equal(PathAdapter.dPathEntry.EType.Circle,adaptive.path[2].type);
        var constrained=path.Expand(.8,16);
        Assert.InRange(constrained.pathIndex,10,legacy.pathIndex-1);
        foreach(var e in constrained.path.Take(constrained.pathIndex-2))
            Assert.InRange(Math.Abs(e.B.x-e.A.x),0,16);
        Assert.Same(adaptive,adaptive.Expand(.8,null));
        foreach(double bad in new[]{0,-1,double.NaN,double.PositiveInfinity})
        {
            Assert.Throws<ArgumentOutOfRangeException>(()=>path.Expand(bad,null));
            Assert.Throws<ArgumentOutOfRangeException>(()=>adaptive.Expand(.8,bad));
        }
    }

    [Theory]
    [InlineData(0,0,120,0,0,0,0,0)]       // coincident endpoints, excursion
    [InlineData(0,0,-100,0,170,0,20,0)]    // collinear backtracking
    [InlineData(0,0,80,150,-60,150,0,0)]   // loop
    [InlineData(0,0,0,100,100,100,100,0)]  // tight curve
    [InlineData(0,0,30,.02,70,-.02,100,0)] // nearly straight
    public void AdaptiveFiniteSegmentErrorAndConnectivity(double x0,double y0,double x1,double y1,
        double x2,double y2,double x3,double y3)
    {
        Pnt2D_d[] points=[P(x0,y0),P(x1,y1),P(x2,y2),P(x3,y3)];
        var path=Curve(points);
        foreach(var matrix in new[]{Mat2D_d.initIdentity(),Mat2D_d.translate(25,-14)*Mat2D_d.scale(-2,3),
            Mat2D_d.scale(0,2)})
        {
            path.outputMatrix=matrix;
            const double tolerance=.4;
            var a=path.Expand(tolerance,null);
            Assert.Equal(points[0],a.path[0].A);
            Assert.Equal(points[^1],a.path[a.pathIndex-1].B);
            for(int i=1;i<a.pathIndex;i++)Assert.Equal(a.path[i-1].B,a.path[i].A);
            var reference=path.Expand(.05,null);
            // Dense sampled points along the true polynomial and chord-to-reference.
            for(int i=0;i<=400;i++)
            {
                double t=i/400d,s=1-t;
                var p=P(s*s*s*x0+3*s*s*t*x1+3*s*t*t*x2+t*t*t*x3,
                    s*s*s*y0+3*s*s*t*y1+3*s*t*t*y2+t*t*t*y3);
                Assert.InRange(Math.Abs(a.Nearest(matrix*p).mv),0,tolerance+1e-8);
            }
            foreach(var e in a.path.Take(a.pathIndex))
            {
                var middle=P((e.A.x+e.B.x)/2,(e.A.y+e.B.y)/2);
                Assert.InRange(Math.Abs(reference.Nearest(matrix*middle).mv),0,tolerance+.05+1e-8);
            }
            var resolved=path.Resolve().Expand(tolerance,null);
            for(int i=-10;i<100;i+=11)
                Assert.Equal(Math.Abs(a.Nearest(P(i,10)).mv),Math.Abs(resolved.Nearest(P(i,10)).mv),6);
        }
    }

    [Fact]
    public void OptionalCountersMatchNormalSerialAndSlicedScan()
    {
        var p=new PathAdapter();
        for(int i=0;i<100;i++)p.Line(P(i*3,0),P(i*3+1,2));
        var a=p.ComputeDistances(13,9,-2,1);
        var b=p.ComputeDistances(13,9,-2,1,out var stats);
        Assert.Equal(a.Cast<double>(),b.Cast<double>());
        Assert.Equal(13*9*5,stats.GroupsConsidered);
        Assert.InRange(stats.GroupsRejected,1,stats.GroupsConsidered-1);
        Assert.InRange(stats.PrimitivesEvaluated,1,13*9*100-1);
        try
        {
            _Threading.Batch.batch=new _Threading.Batch(3);
            var c=p.ComputeDistances(13,9,-2,1,out var parallel);
            Assert.Equal(a.Cast<double>(),c.Cast<double>());Assert.Equal(stats,parallel);
        }
        finally
        {
            var batch=_Threading.Batch.batch;_Threading.Batch.batch=null;
            if(batch is not null){batch.Exit();batch.Complete?.Dispose();batch.Initiate.Dispose();}
        }
    }
}
