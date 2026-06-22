/*
 * Buffer.cpp
 *
 *  Created on: Jun 4, 2016
 *      Author: john
 */

#include "GLStub.h"

//void Error(const char *msg);

 unsigned int GenBuffer(void)
 {
	 unsigned int r;

	 glGenBuffers(1,&r);
     Error("GenBuffer Error\n");

     return r;
 }

 void BufferData(unsigned int Buffer, void *Data, int Length)
 {
	 glBindBuffer(GL_ARRAY_BUFFER, Buffer);
     Error("BufferData:glBindBuffer Error\n");
	 glBufferData(GL_ARRAY_BUFFER, Length, Data, GL_STATIC_DRAW);
     Error("BufferData:glBufferData Error\n");
 }

void BufferIndexData(unsigned int Buffer, void *Data, int Length)
{
     glBindBuffer(GL_ELEMENT_ARRAY_BUFFER, Buffer);
    Error("BufferIndexData:glBindBuffer Error\n");
     glBufferData(GL_ELEMENT_ARRAY_BUFFER, Length, Data, GL_STATIC_DRAW);
    Error("BufferIndexData:glBufferData Error\n");
}


void NamedBufferData(unsigned int Buffer, void *Data, int Length)
{
	glNamedBufferData(Buffer, Length, Data, GL_STATIC_DRAW);
    Error("NamedBufferData:glNamedBufferData Error\n");
}


void BindBuffer(unsigned int Buffer)
 {
	 glBindBuffer(GL_ARRAY_BUFFER, Buffer);
     Error("BindBuffer:glBindBuffer\n");
 }

void BindIndexBuffer(unsigned int Buffer)
{
    glBindBuffer(GL_ELEMENT_ARRAY_BUFFER, Buffer);
    Error("BindIndexBuffer:glBindBuffer\n");
}

void DestroyBuffer(unsigned int Buffer)
 {
	 glDeleteBuffers(1, &Buffer);
     Error("DestroyBuffer\n");
 }

 void EnableVertexAttribArray(unsigned int Buffer, int Index)
 {
	 glBindBuffer(GL_ARRAY_BUFFER, Buffer);
     Error("EnableVertexAttribArray:glBindBuffer\n");
	 glEnableVertexAttribArray(Index);
     Error("EnableVertexAttribArray:glEnableVertexAttribArray\n");

 }

 unsigned int GenVAO (void)
 {
	 unsigned int VAO;

	 glGenVertexArrays(1, &VAO);
     Error("GenVAO:glGenVertexArrays\n");
	 glBindVertexArray(VAO);
     Error("GenVAO:glBindVertexArray\n");

	 return VAO;
 }

 void DeleteVAO (uint VAO)
 {
	 glDeleteVertexArrays(1, &VAO);
     Error("DeleteVAO\n");
 }


 void BindVertexArray(unsigned int Array)
 {
	 glBindVertexArray(Array);
     Error("BindVertexArray\n");
 }

 char _ERROR_[4096];

 unsigned int Shader(const char *Source, bool isVertex)
 {
	 int l = 0;

	 while (Source[l] != 0) l++;;

	 unsigned int s = glCreateShader(isVertex ? GL_VERTEX_SHADER : GL_FRAGMENT_SHADER);
	 if (s == 0) return 0;

	 glShaderSource(s, 1, &Source, &l);
	 glCompileShader(s);

	 int iCompilationStatus;
	 glGetShaderiv(s, GL_COMPILE_STATUS, &iCompilationStatus);

	 if(iCompilationStatus == GL_FALSE)
	 {
		 int length = 0;

		 GLint logSize = 0;
		 glGetShaderiv(s, GL_INFO_LOG_LENGTH, &logSize);

		 if (logSize > 4096)
			 {	printf("LOG OVERFLOW\n");
			 	 fflush(stdout);
			 	 throw 1;
			 }

		 glGetShaderInfoLog(s, logSize, &length, _ERROR_);

		 return 0;
	 }

	 return s;
 }

 char *TextError(void)
 {
	 return _ERROR_;
 }


 void DeleteShader(unsigned int s)
 {
	 glDeleteShader(s);
     Error("DeleteShader\n");
 }

 unsigned int Program(unsigned int Fragment, unsigned int Vertex)
 {
	 unsigned int p = glCreateProgram();
	 glAttachShader(p, Fragment);
	 glAttachShader(p, Vertex);

	 glLinkProgram(p);

	 int iLinkStatus;
	 glGetProgramiv(p, GL_LINK_STATUS, &iLinkStatus);
	 if (iLinkStatus == GL_TRUE) return p;

	 glDeleteProgram(p);
	 return 0;
 }

 void UseProgram(int p)
 {
	 glUseProgram(p);
     Error("UseProgram\n");
 }

 void DeleteProgram(int p)
 {
	 glDeleteProgram(p);
     Error("DeleteProgram\n");
 }

 void UniformVertex3 (uint Program, char *Parameter, double *val)
 {
 	int L = glGetUniformLocation(Program, Parameter);
     Error("UniformVertex3:glGetUniformLocation\n");
 	glUniform3f(L, (float) val[0], (float) val[1], (float) val[2]);
     Error("UniformVertex3:glUniform3d\n");
 }

 void UniformVertex4 (uint Program, char *Parameter, double *val)
  {
  	int L = glGetUniformLocation(Program, Parameter);
      Error("UniformVertex4:glGetUniformLocation\n");
      glUniform4f(L, (float) val[0], (float) val[1], (float) val[2], (float) val[3]);
      Error("UniformVertex4:glUniform4f\n");
  }

 void UniformColor4 (uint Program, char *Parameter, double *val)
   {
   	int L = glGetUniformLocation(Program, Parameter);
       Error("UniformColor4:glGetUniformLocation\n");
       glUniform4f(L, (float) val[0], (float) val[1], (float) val[2], (float) val[3]);
       Error("UniformColor4:glUniform4f\n");

   }


 void Uniformi (uint Program, char *Parameter, int val)
  {
      int L = glGetUniformLocation(Program, Parameter);
      {
          char txt[1024];
          sprintf(txt, "Uniformi:glGetUniformLocation [%s]\n", Parameter);

          if (L == -1)
          {
             printf("%s", txt);
              Error(txt);
          }
          else Error(txt);
      }

      glUniform1i(L, val);
      Error("Uniformi:glUniform1i\n");

  }

 void Uniformf (uint Program, char *Parameter, float val)
   {
   	int L = glGetUniformLocation(Program, Parameter);
       Error("Uniformf:glGetUniformLocation\n");

       glUniform1f(L, val);
       Error("Uniformf:glUniform1f\n");

   }


 void VertexAttribPointer(	uint index,
  	int size,
  	int type,
  	bool normalized,
  	int stride,
  	void * Offset)
 {
	 glVertexAttribPointer(index, size, type, normalized, stride, Offset);
     Error("VertexAttribPointer\n");
 }

