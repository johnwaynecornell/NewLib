/*
 * GLStub.h
 *
 *  Created on: Aug 12, 2015
 *      Author: john
 */

#ifndef GLSTUB_H_
#define GLSTUB_H_

#include <stdio.h>
#include <stdlib.h>

#define GL_GLEXT_PROTOTYPES

#include <GL/gl.h>
#include <GL/glext.h>


extern "C"
{

struct vert2 {
    double x;
    double y;
};

struct vert3 {
    double x;
    double y;
    double z;
};


struct vert4 {
    double x;
    double y;
    double z;
    double w;
};

struct vertex {
    vert4 coord;
    vert3 norm;
    vert4 color;
    vert2 textel;
};

void DrawBuffer(int Buffer);

void ClearVars(vert4 *color, float depth);
void Viewport(int x, int y, int w, int h);

void ViewMatrix(double matrix[16]);
void ProjMatrix(double matrix[16]);

void BeginSceen3(void);
void BeginSceen(bool UseTexture);
void EndSceen(void);

void DrawBufferLines(vertex *Buffer, int Count, int *Index);
void DrawBufferTriangles(vertex *Buffer, int Count, int *Index);

uint CreateTexture(int Width, int Height);
uint CreateTexture2(int Width, int Height, int internal_format, int format, int type);
void DestroyTexture(uint Texture);

void WrapMode(uint Texture, int xMode, int yMode);

void GetPixels(uint Texture, void *Mem);
void SetPixels(uint Texture, int Width, int Height, void *Mem);

void GetPixels2(uint Texture, int format, int type, void *Mem);
void SetPixels2(uint Texture, int Width, int Height, int internal_format, int format, int type, void *Mem);

uint CreateTexture3D(int Width, int Height, int Depth);
uint CreateTexture23D(int Width, int Height, int Depth, int internal_format, int format, int type);
void WrapMode3D(uint Texture, int xMode, int yMode, int zMode);
void DestroyTexture3D(uint TEXTURE);
void GetPixels3D(uint TEXTURE, void *Mem);
void GetPixels23D(uint TEXTURE, int format, int type, void *Mem);
void SetPixels3D(uint TEXTURE, int Width, int Height, int Depth, void *Mem);
void SetPixels23D(uint TEXTURE, int Width, int Height, int Depth, int internal_format, int format, int type, void *Mem);
void SelectTexture3D(uint TEXTURE);
void EnableTexture3D();

void SelectTexture(uint Texture);

void enumValues(const char *Catagory, void (*enumfunc)(const char *Name, int Value));

void BeginRenderToTexture(uint Texture, int w, int h);
void EndRenderToTexture(void);

void *CreateContext(void **_Display, void **_Window, bool Stereo, bool useV2);
bool GLWindowMessageIteration(void *_Ctx, void *_Display, void *_Window, void (*ExposeProc)(void));
void MakeContextCurrent(void *_Display, void *_Window, void *Context);
void SwapBuffers(void *_Display, void *_Window);
void DestroyContext(void *_Display, void *Context);

void ResizeWindow(void *_Display, void *_Window, int width, int height);
void MoveWindow(void *_Display, void *_Window, int X, int Y);

void DrawArrays(int Offset, int Length);
void DrawArraysPoints(int Offset, int Length);
void DrawArraysStrip(int Offset, int Length);
void DrawArraysLines(int Offset, int Length);

void DrawElements(int Offset, int Length);
void DrawElementsStrip(int Offset, int Length);
void DrawElementsLines(int Offset, int Length);

bool RasterPos(double x, double y, double z, double w);
bool WindowPos(double x, double y, double z);
bool SelectBuffer(int Buffer, bool read);
bool ReadPixels(int x, int y, int width, int height, GLenum format, GLenum type, GLvoid *data);
bool DrawPixels(int width, int height, GLenum format, GLenum type, GLvoid *data);
void DrawFramebuffer(void *data, int width, int height);

unsigned int GenBuffer(void);
void BufferData(unsigned int Buffer, void *Data, int Length);
void NamedBufferData(unsigned int Buffer, void *Data, int Length);
void BindBuffer(unsigned int Buffer);
void DestroyBuffer(unsigned int Buffer);
void EnableVertexAttribArray(unsigned int Buffer, int Index);
void BindBuffer(unsigned int Buffer);

void Ortho(int width, int height);

void BufferIndexData(unsigned int Buffer, void *Data, int Length);
void BindIndexBuffer(unsigned int Buffer);

unsigned int GenVAO(void);
void DeleteVAO(uint VAO);
void BindVertexArray(unsigned int Array);

void VertexAttribPointer(uint index,
                         int size,
                         int type,
                         bool normalized,
                         int stride,
                         void *Offset);

unsigned int Shader(const char *Source, bool isVertex);
int Error(const char *msg);
char *TextError(void);
void DeleteShader(unsigned int s);
unsigned int Program(unsigned int Fragment, unsigned int Vertex);
void UseProgram(int p);
void DeleteProgram(int p);

void UniformVertex3(uint Program, char *Parameter, double *val);
void UniformVertex4(uint Program, char *Parameter, double *val);
void UniformColor4(uint Program, char *Parameter, double *val);
void Uniformi(uint Program, char *Parameter, int val);
void Uniformf(uint Program, char *Parameter, float val);

int UniformLocation(uint Program, char *Parameter);
int AttributeLocation(uint Program, char *Parameter);

void LoadMatrix(uint Program, char *Name, double *Matrix);

uint GenSampler(void);
void SamplerSetFiltering(uint uiSampler, int a_Mag, int a_Min);
void BindTexture(uint Texture, uint uiSampler);
void BindTexture3D(uint Texture, uint uiSampler);
void DeleteSampler(uint uiSampler);

void SamplerUniform(uint uiSampler, uint Program, char *Variable);

void EnableTexture2D();

unsigned int Texture0(void);

void DrawFramebuffer(void *data, int width, int height);


uint Texture0(void);

void Flush(void);
void Finish(void);

}

#endif /* GLSTUB_H_ */
