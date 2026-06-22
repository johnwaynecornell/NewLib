//
// Created by jwc on 11/18/20.
//

#include "GLStub.h"

#include <cstring>
#include "GLStub.h"

uint CreateTexture3D(int Width, int Height, int Depth)
{
    //glEnable (GL_TEXTURE_2D);
    //Error("glEnable (GL_TEXTURE_2D);\n");

    GLuint t[1];
    glGenTextures(1, t);
    Error("glGenTextures Error\n");

    //glActiveTexture((GLuint) t[0]+ GL_TEXTURE0);
    glBindTexture(GL_TEXTURE_3D, t[0]);
    Error("glBindTexture Error\n");

    //void *m = new char[Width*Height*4];


    glTexImage3D( GL_TEXTURE_3D, 0, GL_RGBA,
                  Width, Height, Depth,
                  0, GL_RGBA, GL_UNSIGNED_BYTE,
                  NULL);
    Error("glTexImage3D Error\n");

    //delete [] (char *) m;

    glTexParameteri( GL_TEXTURE_3D, GL_TEXTURE_MAG_FILTER, GL_NEAREST);
    Error("glTexParameteri Error\n");
    glTexParameteri( GL_TEXTURE_3D, GL_TEXTURE_MIN_FILTER, GL_NEAREST);
    Error("glTexParameteri Error\n");

    return (uint)t[0];
}

uint CreateTexture23D(int Width, int Height, int Depth, int internal_format, int format, int type)
{
    //glEnable (GL_TEXTURE_2D);
    //Error("glEnable (GL_TEXTURE_2D);\n");

    GLuint t[1];
    glGenTextures(1, t);
    Error("glGenTextures Error\n");

    //glActiveTexture((GLuint) t[0]+ GL_TEXTURE0);
    glBindTexture(GL_TEXTURE_3D, t[0]);
    Error("glBindTexture Error\n");

    //void *m = new char[Width*Height*4];

    glTexImage3D( GL_TEXTURE_3D, 0, internal_format,
                  Width, Height, Depth,
                  0, format, type,
                  NULL);
    Error("glTexImage3D Error\n");

    //delete [] (char *) m;

    glTexParameteri( GL_TEXTURE_3D, GL_TEXTURE_MAG_FILTER, GL_NEAREST);
    Error("glTexParameteri Error\n");
    glTexParameteri( GL_TEXTURE_3D, GL_TEXTURE_MIN_FILTER, GL_NEAREST);
    Error("glTexParameteri Error\n");

    return (uint)t[0];
}


void WrapMode3D(uint Texture, int xMode, int yMode, int zMode)
{
    glTexParameteri( GL_TEXTURE_3D, GL_TEXTURE_WRAP_S, xMode);
    Error("glTexParameteri Error\n");
    glTexParameteri( GL_TEXTURE_3D, GL_TEXTURE_WRAP_T, yMode);
    Error("glTexParameteri Error\n");
    glTexParameteri( GL_TEXTURE_3D, GL_TEXTURE_WRAP_R, zMode);
    Error("glTexParameteri Error\n");

}

void DestroyTexture3D(uint TEXTURE)
{
    GLuint t[1];
    t[0] = (GLuint) TEXTURE;
    glDeleteTextures(1, t);

    Error("DestroyTEXTURE Error\n");


}

void GetPixels3D(uint TEXTURE, void *Mem)
{
    SelectTexture3D(TEXTURE);
    glGetTexImage( GL_TEXTURE_3D, 0,
                   GL_RGBA, GL_UNSIGNED_BYTE,
                   Mem);

    Error("GetPixels3D Error\n");

}

void GetPixels23D(uint TEXTURE, int format, int type, void *Mem)
{
    SelectTexture3D(TEXTURE);
    glGetTexImage( GL_TEXTURE_3D, 0,
                   format, type,
                   Mem);

    Error("GetPixels23D Error\n");

}

void SetPixels3D(uint TEXTURE, int Width, int Height, int Depth, void *Mem)
{
    SelectTexture3D(TEXTURE);
    glTexImage3D( GL_TEXTURE_3D, 0, GL_RGBA,
                  Width, Height,Depth,
                  0, GL_RGBA, GL_UNSIGNED_BYTE,
                  Mem);

    Error("SetPixels3D Error\n");
}


void SetPixels23D(uint TEXTURE, int Width, int Height, int Depth, int internal_format, int format, int type, void *Mem)
{
    SelectTexture3D(TEXTURE);
    glTexImage3D( GL_TEXTURE_3D, 0, internal_format,
                  Width, Height, Depth,
                  0, format, type,
                  Mem);

    Error("SetPixels23D Error\n");
}

void SelectTexture3D(uint TEXTURE)
{
    glBindTexture(GL_TEXTURE_3D, (GLuint) TEXTURE);
    //glActiveTexture((GLuint) TEXTURE + GL_TEXTURE0);

    Error("SelectTexture3D Error\n");
}

void EnableTexture3D()
{
    glEnable(GL_TEXTURE_3D);
    Error("EnableTexture3D Error\n");
}

