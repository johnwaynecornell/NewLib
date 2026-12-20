// MIT License
// Copyright (c) 2024 John W. Cornell
// See LICENSE file in the project root for full license information.
using System;
using System.Collections.Generic;
using System.Reflection;
using System.Threading;
using Lightning;
using NewLib;

namespace GLInterop
{
    public abstract class Model
    {
        protected Mat3D_d _basePose = Mat3D_d.Identity;
        protected Mat3D_d _pose = Mat3D_d.Identity;

        protected  Mat3D_d _computedMatrix;

        public bool selected = false;

        public ArgumentDelegate<Model> preDraw = null;
        public ArgumentDelegate<Model> postDraw = null;

        public bool Selectable = true;
        public Mat3D_d computedMatrix
        {
            get { return _computedMatrix; }

            set { _computedMatrix = value;
                computedMatrix_inverse = value.Inverse();
            }
        }
        
        public Mat3D_d computedMatrix_inverse;

        public List<Model> nested = new List<Model>();

        public object data;

        public Pnt3D_dVolume boundingBox;
        
        public Dictionary<String, Object> Uniforms = new Dictionary<string, object>();

        public virtual Mat3D_d basePose
        {
            get { return _basePose; }
            set { _basePose = value;
                pose = value;
            }
        }

        public virtual Mat3D_d pose
        {
            get { return _pose; }
            set { _pose = value; }
        }

        public Model()
        {
            pose = Mat3D_d.Identity;
            
        }

        public abstract Model Clone();
        
        public void MakeLike(Model other)
        {
            this.basePose = other.basePose;
            this.pose = other.pose;

            foreach (KeyValuePair<String, Object> kv in other.Uniforms)
            {
                Uniforms[kv.Key] = kv.Value;
            }

            this.data = other.data;

            foreach (Model m in other.nested) nested.Add(m.Clone());

            computedMatrix = other.computedMatrix;

            selected = other.selected;

            boundingBox = other.boundingBox;
        }


        public virtual bool bound_userspace(Vec3D_d pnt)
        {
            pnt = computedMatrix_inverse * pnt;
            return bound(pnt);
        }

        public virtual bool bound(Vec3D_d pnt)
        {
            return boundingBox.contains(pnt);
        }
        
        public Model this[params int[] pth]
        {
            get
            {
                Model m = this;
                foreach (int i in pth)
                {
                    m = m.nested[i];
                }

                return m;
            }
        }

        public virtual void callDraw(Mat3D_d origin, Mat3D_d transform)
        {
            if (preDraw != null) preDraw(this);
            Draw(origin, transform);
            if (postDraw != null) postDraw(this);
        }

        
        protected virtual void Draw(Mat3D_d origin, Mat3D_d transform)
        {
            Mat3D_d o = origin * pose;
            
            foreach (Model m in nested) m.callDraw(o, transform);
        }
    }

    public class ModelHandle : Model
    {
        public Model Subject;
        
        protected override void Draw(Mat3D_d origin, Mat3D_d transform)
        {
            Mat3D_d o = origin * pose;

            computedMatrix = o;
            
            Subject.callDraw(o, transform);
            foreach (Model m in nested) m.callDraw(o, transform);
        }

        public override Model Clone()
        {
            ModelHandle R = new ModelHandle();
            R.MakeLike(this);
            R.Subject = Subject.Clone();

            return R;
        }
    }

    
    public class Model_BasicVertexIndexed : Model
    {
        public VAO _model;
        public Buffer _buffer;
        public IndexBuffer _IndexBuffer;
        public Program program;

        public BasicVertex[] vertices;
        public int[] indices;
        public int[] frame;
        
        public enum Mode
        {
            Solid, Points, Wireframe
        }

        public Mode mode;


        public Model_BasicVertexIndexed(Program prog)
        {
            prog.Use();
            _model = new VAO();
            _model.Bind();
            _buffer = Element.GetBuffer(prog, _model, typeof(BasicVertex));
            _IndexBuffer = new IndexBuffer();

            program = prog;
        }

        public override Model Clone()
        {
            Model_BasicVertexIndexed R = new Model_BasicVertexIndexed(program);
            R.MakeLike(this);
            R.vertices = (BasicVertex[]) vertices.Clone();
            R.indices = (int[]) indices.Clone();
            
            R.fillBuffers();

            foreach (Segment s in segments)
            {
                R.segments.Add(s.Clone());   
            }
            
            R.modelViewMatrixKey = modelViewMatrixKey;

            return R;
        }

        private void innerFrameAdd(List<int> connections, int A, int B)
        {
            for (int i = 0; i < connections.Count; i += 2)
            {
                if ((connections[i + 0] == A) && (connections[i + 1] == B)) return;
                if ((connections[i + 0] == B) && (connections[i + 1] == A)) return;
            }

            connections.Add(A);
            connections.Add(B);

        }
        
        public void genFrame()
        {
            List<int> connections = new List<int>();

            for (int O = 0; O < indices.Length; O += 3)
            {
                int A = indices[O + 0];
                int B = indices[O + 1];
                int C = indices[O + 2];

                innerFrameAdd(connections, A, B);
                innerFrameAdd(connections, B, C);
                innerFrameAdd(connections, C, A);
            }

            frame = connections.ToArray();
        }
        
        public virtual void fillBuffers()
        {
            _buffer.Data(vertices, vertices.Length * System.Runtime.InteropServices.Marshal.SizeOf<BasicVertex>());
            if (mode != Mode.Wireframe) _IndexBuffer.Data(indices);
            else _IndexBuffer.Data(frame);
        }

        public void initAndCompute(List<BasicVertex> vertices, List<int> indices, IEnumerable<Segment> segments)
        {
            this.vertices = new BasicVertex[vertices.Count];
            this.indices = new int[indices.Count];
            
            vertices.CopyTo(this.vertices);
            indices.CopyTo(this.indices);
            
            ComputeNormals();
            fillBuffers();
            
            this.segments = new List<Segment>();
            foreach (Segment s in segments) this.segments.Add(s);
        }
        public void initNoCompute(List<BasicVertex> vertices, List<int> indices, IEnumerable<Segment> segments)
        {
            this.vertices = new BasicVertex[vertices.Count];
            this.indices = new int[indices.Count];
            
            vertices.CopyTo(this.vertices);
            indices.CopyTo(this.indices);
            
            fillBuffers();
            
            this.segments = new List<Segment>();
            foreach (Segment s in segments) this.segments.Add(s);
        }
        
        public class Segment
        {
            public int Offset;
            public int Length;
            public Dictionary<String, Texture> Textures = new Dictionary<string, Texture>();
            public Dictionary<String, Object> Uniforms = new Dictionary<string, object>();

            public Segment Clone()
            {
                Segment r = new Segment();
                r.Offset = Offset;
                r.Length = Length;
                
                foreach (KeyValuePair<String, Texture> kv in Textures) r.Textures[kv.Key] = kv.Value;
                foreach (KeyValuePair<String, object> kv in Uniforms) r.Uniforms[kv.Key] = kv.Value;

                return r;
            }
        }
        
        public List<Segment> segments = new List<Segment>();
        
        public String modelViewMatrixKey = "modelViewMatrix";

        public override void callDraw(Mat3D_d origin, Mat3D_d transform)
        {
            program.Use();

            base.callDraw(origin, transform);
        }

        public Vec3D_d[] AppliedVertices;

        public virtual void ApplyMatrices_Hard(Mat3D_d origin)
        {
            Mat3D_d o = origin * pose;
            computedMatrix = o;
            
            AppliedVertices = new Vec3D_d[vertices.Length];

            for (int i = 0; i < vertices.Length; i++)
            {
                AppliedVertices[i] = o * vertices[i].Position;
            }

            foreach (Model m in nested)
            {
                if (m is Model_BasicVertexIndexed) (m as Model_BasicVertexIndexed).ApplyMatrices_Hard(o);
            }

        }

        protected override void Draw(Mat3D_d origin, Mat3D_d transform)
        {
            Mat3D_d o = origin * pose;

            computedMatrix = o;
            
            program.Use();
            program.Uniform(modelViewMatrixKey, transform * o);
            
            _model.Bind();
            _buffer.Bind();
            _IndexBuffer.Bind();

            program.Uniform("selected", selected ? 1 : 0);
            
            foreach (KeyValuePair<String, Object> kv in Uniforms)
            {
                MethodInfo setter =
                    typeof(Program).GetMethod("Uniform", new Type[] {typeof(String), kv.Value.GetType()});
                setter.Invoke(program, new object[] {kv.Key, kv.Value});
            }
            
            foreach (Segment s in segments)
            {
                foreach (KeyValuePair<String, Texture> kv in s.Textures)
                {
                    kv.Value.Sampler.SamplerUniform(program, kv.Key);
                }
                
                foreach (KeyValuePair<String, Object> kv in s.Uniforms)
                {
                    MethodInfo setter =
                        typeof(Program).GetMethod("Uniform", new Type[] {typeof(String), kv.Value.GetType()});
                    setter.Invoke(program, new object[] {kv.Key, kv.Value});
                }
                
                if (mode == Mode.Solid) GLInterop.GL.DrawElements(s.Offset, s.Length);
                else if (mode == Mode.Points) GL.DrawArraysPoints(0,vertices.Length);
                else if (mode == Mode.Wireframe) GL.DrawElementsLines(0, frame.Length);
                
                //GL.Finish();
            }
            
            base.Draw(origin, transform);
        }

        public void ComputeNormalsDouble()
        {
            Pnt3D_d n = new Pnt3D_d();

            int[] count = new int[vertices.Length];

            for (int i = 0;
                i < vertices.Length;
                i++) vertices[i].Normal = n;

            for (int i = 0;
                i < indices.Length;
                i += 3)
            {
                n = Pnt3D_d.normal(vertices[indices[i + 0]].Position, vertices[indices[i + 1]].Position,
                    vertices[indices[i + 2]].Position);

                for (int ii = 0; ii < 3; ii++)
                {
                    int dex = indices[i + ii];

                    Pnt3D_d o = vertices[dex].Normal;
                    o.x += n.x;
                    o.y += n.y;
                    o.z += n.z;

                    vertices[dex].Normal = o;
                    count[dex]++;
                }
            }

            boundingBox = Pnt3D_dVolume.Infinity_Inv;
            
            for (int i = 0;
                i < vertices.Length;
                i++)
            {
                Vec3D_d p = vertices[i].Position;

                boundingBox = boundingBox.contain(p);
                
                int c = count[i];
                if (c != 0)
                {
                    double x = 1.0 / c;

                    Pnt3D_d o = vertices[i].Normal;
                    o.x *= x;
                    o.y *= x;
                    o.z *= x;

                    vertices[i].Normal = o;
                }
            }
        }
        
        public void ComputeNormals()
        {
            long[] counts = new long[vertices.Length];

            int triangles = indices.Length / 3;
         
            Pnt3D_l[] normals = new Pnt3D_l[vertices.Length];

            double scale = 0x10000000;
            
            _Threading.Batch.Distribute((B, E, entry, P) =>
            {
                int b = (int) B;
                int e = (int) E;
                
                int i = b + (b << 1);
                int i2 = e + (e << 1);

                for (int _i = i;  _i < i2; _i += 3)
                {
                    Pnt3D_l n = Pnt3D_d.normal(vertices[indices[_i + 0]].Position, vertices[indices[_i + 1]].Position,
                                    vertices[indices[_i + 2]].Position).normalize() * scale;
                    
                    for (int ii = 0; ii < 3; ii++)
                    {
                        int dex = indices[_i + ii];

                        Interlocked.Add(ref normals[dex].x, n.x);
                        Interlocked.Add(ref normals[dex].y, n.y);
                        Interlocked.Add(ref normals[dex].z, n.z);

                        Interlocked.Increment(ref counts[dex]);
                    }

                    //i += 3;
                }

                return null;
            }, 0, triangles, null);
            
            object?[] R = _Threading.Batch.Distribute((start, end, entry, param) =>
            {
                Pnt3D_dVolume Vol = Pnt3D_dVolume.Infinity_Inv;

                for (int i = (int) start; i < (int)end; i++)
                {
                    Vec3D_d p = vertices[i].Position;

                    Vol = Vol.contain(p);

                    long c = counts[i];
                    if (c != 0)
                    {
                        double x = 1.0 / (c*scale);

                        vertices[i].Normal = (Pnt3D_d) normals[i] * x;
                    }
                }

                return Vol;
            }, 0, vertices.Length, null);
            
            boundingBox = Pnt3D_dVolume.Infinity_Inv;

            for (int i = 0; i < R.Length; i++) boundingBox = boundingBox.contain((Pnt3D_dVolume) (R[i] ?? throw new InvalidOperationException("Normal computation did not return a bounding volume.")));
        }
    }
}