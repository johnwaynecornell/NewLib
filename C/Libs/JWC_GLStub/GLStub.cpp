#include <cstring>
#include "GLStub.h"

vert4 clearColor;
float clearDepth;

double viewMatrix[16];
double projMatrix[16];

int Error(const char *msg)
{

	int e = glGetError();

	if (e == GL_NO_ERROR) return e;

	const char *C;

	if (e == GL_NO_ERROR) C = "GL_NO_ERROR";
	if (e == GL_INVALID_ENUM) C = "GL_INVALID_ENUM";
	if (e == GL_INVALID_VALUE) C = "GL_INVALID_VALUE";
	if (e == GL_INVALID_OPERATION) C = "GL_INVALID_OPERATION";
	if (e == GL_STACK_OVERFLOW) C = "GL_STACK_OVERFLOW";
	if (e == GL_STACK_UNDERFLOW) C = "GL_STACK_UNDERFLOW";
	if (e == GL_OUT_OF_MEMORY) C = "GL_OUT_OF_MEMORY";

	printf("[%s] %s\n", C, msg);
	fflush(stdout);

	return e;
}

struct enumEntry
{
    const char *name;
    int value;
};

struct enumCatagory
{
    const char *name;
    enumEntry *entries;
};

enumEntry internal_formats[] =
        {
                {"GL_DEPTH_COMPONENT",                    GL_DEPTH_COMPONENT},
                {"GL_DEPTH_STENCIL",                      GL_DEPTH_STENCIL},
                {"GL_RED",                                GL_RED},
                {"GL_RG",                                 GL_RG},
                {"GL_RGB",                                GL_RGB},
                {"GL_RGBA",                               GL_RGBA},
                {"GL_R8",                                 GL_R8},
                {"GL_R8_SNORM",                           GL_R8_SNORM},
                {"GL_R16",                                GL_R16},
                {"GL_R16_SNORM",                          GL_R16_SNORM},
                {"GL_RG8",                                GL_RG8},
                {"GL_RG8_SNORM",                          GL_RG8_SNORM},
                {"GL_RG16",                               GL_RG16},
                {"GL_RG16_SNORM",                         GL_RG16_SNORM},
                {"GL_R3_G3_B2",                           GL_R3_G3_B2},
                {"GL_RGB4",                               GL_RGB4},
                {"GL_RGB5",                               GL_RGB5},
                {"GL_RGB8",                               GL_RGB8},
                {"GL_RGB8_SNORM",                         GL_RGB8_SNORM},
                {"GL_RGB10",                              GL_RGB10},
                {"GL_RGB12",                              GL_RGB12},
                {"GL_RGB16_SNORM",                        GL_RGB16_SNORM},
                {"GL_RGBA2",                              GL_RGBA2},
                {"GL_RGBA4",                              GL_RGBA4},
                {"GL_RGB5_A1",                            GL_RGB5_A1},
                {"GL_RGBA8",                              GL_RGBA8},
                {"GL_RGBA8_SNORM",                        GL_RGBA8_SNORM},
                {"GL_RGB10_A2",                           GL_RGB10_A2},
                {"GL_RGB10_A2UI",                         GL_RGB10_A2UI},
                {"GL_RGBA12",                             GL_RGBA12},
                {"GL_RGBA16",                             GL_RGBA16},
                {"GL_SRGB8",                              GL_SRGB8},
                {"GL_SRGB8_ALPHA8",                       GL_SRGB8_ALPHA8},
                {"GL_R16F",                               GL_R16F},
                {"GL_RG16F",                              GL_RG16F},
                {"GL_RGB16F",                             GL_RGB16F},
                {"GL_RGBA16F",                            GL_RGBA16F},
                {"GL_R32F",                               GL_R32F},
                {"GL_RG32F",                              GL_RG32F},
                {"GL_RGB32F",                             GL_RGB32F},
                {"GL_RGBA32F",                            GL_RGBA32F},
                {"GL_R11F_G11F_B10F",                     GL_R11F_G11F_B10F},
                {"GL_RGB9_E5",                            GL_RGB9_E5},
                {"GL_R8I",                                GL_R8I},
                {"GL_R8UI",                               GL_R8UI},
                {"GL_R16I",                               GL_R16I},
                {"GL_R16UI",                              GL_R16UI},
                {"GL_R32I",                               GL_R32I},
                {"GL_R32UI",                              GL_R32UI},
                {"GL_RG8I",                               GL_RG8I},
                {"GL_RG8UI",                              GL_RG8UI},
                {"GL_RG16I",                              GL_RG16I},
                {"GL_RG16UI",                             GL_RG16UI},
                {"GL_RG32I",                              GL_RG32I},
                {"GL_RG32UI",                             GL_RG32UI},
                {"GL_RGB8I",                              GL_RGB8I},
                {"GL_RGB8UI",                             GL_RGB8UI},
                {"GL_RGB16I",                             GL_RGB16I},
                {"GL_RGB16UI",                            GL_RGB16UI},
                {"GL_RGB32I",                             GL_RGB32I},
                {"GL_RGB32UI",                            GL_RGB32UI},
                {"GL_RGBA8I",                             GL_RGBA8I},
                {"GL_RGBA8UI",                            GL_RGBA8UI},
                {"GL_RGBA16I",                            GL_RGBA16I},
                {"GL_RGBA16UI",                           GL_RGBA16UI},
                {"GL_RGBA32I",                            GL_RGBA32I},
                {"GL_RGBA32UI",                           GL_RGBA32UI},
                {"GL_COMPRESSED_RED",                     GL_COMPRESSED_RED},
                {"GL_COMPRESSED_RG",                      GL_COMPRESSED_RG},
                {"GL_COMPRESSED_RGB",                     GL_COMPRESSED_RGB},
                {"GL_COMPRESSED_RGBA",                    GL_COMPRESSED_RGBA},
                {"GL_COMPRESSED_SRGB",                    GL_COMPRESSED_SRGB},
                {"GL_COMPRESSED_SRGB_ALPHA",              GL_COMPRESSED_SRGB_ALPHA},
                {"GL_COMPRESSED_RED_RGTC1",               GL_COMPRESSED_RED_RGTC1},
                {"GL_COMPRESSED_SIGNED_RED_RGTC1",        GL_COMPRESSED_SIGNED_RED_RGTC1},
                {"GL_COMPRESSED_RG_RGTC2",                GL_COMPRESSED_RG_RGTC2},
                {"GL_COMPRESSED_SIGNED_RG_RGTC2",         GL_COMPRESSED_SIGNED_RG_RGTC2},
                {"GL_COMPRESSED_RGBA_BPTC_UNORM",         GL_COMPRESSED_RGBA_BPTC_UNORM},
                {"GL_COMPRESSED_SRGB_ALPHA_BPTC_UNORM",   GL_COMPRESSED_SRGB_ALPHA_BPTC_UNORM},
                {"GL_COMPRESSED_RGB_BPTC_SIGNED_FLOAT",   GL_COMPRESSED_RGB_BPTC_SIGNED_FLOAT},
                {"GL_COMPRESSED_RGB_BPTC_UNSIGNED_FLOAT", GL_COMPRESSED_RGB_BPTC_UNSIGNED_FLOAT},
                { NULL, -1 }
        };

enumEntry pixel_formats[] =
        {
                {"GL_RED",             GL_RED},
                {"GL_RG",              GL_RG},
                {"GL_RGB",             GL_RGB},
                {"GL_BGR",             GL_BGR},
                {"GL_RGBA",            GL_RGBA},
                {"GL_BGRA",            GL_BGRA},
                {"GL_RED_INTEGER",     GL_RED_INTEGER},
                {"GL_RG_INTEGER",      GL_RG_INTEGER},
                {"GL_RGB_INTEGER",     GL_RGB_INTEGER},
                {"GL_BGR_INTEGER",     GL_BGR_INTEGER},
                {"GL_RGBA_INTEGER",    GL_RGBA_INTEGER},
                {"GL_BGRA_INTEGER",    GL_BGRA_INTEGER},
                {"GL_STENCIL_INDEX",   GL_STENCIL_INDEX},
                {"GL_DEPTH_COMPONENT", GL_DEPTH_COMPONENT},
                {"GL_DEPTH_STENCIL",   GL_DEPTH_STENCIL},
                { NULL, -1 }
        };

enumEntry data_types[] =
        {
                {"GL_UNSIGNED_BYTE", GL_UNSIGNED_BYTE},
                {"GL_BYTE", GL_BYTE},
                {"GL_UNSIGNED_SHORT", GL_UNSIGNED_SHORT},
                {"GL_SHORT", GL_SHORT},
                {"GL_UNSIGNED_INT", GL_UNSIGNED_INT},
                {"GL_INT", GL_INT},
                {"GL_HALF_FLOAT", GL_HALF_FLOAT},
                {"GL_FLOAT", GL_FLOAT},
                {"GL_UNSIGNED_BYTE_3_3_2", GL_UNSIGNED_BYTE_3_3_2},
                {"GL_UNSIGNED_BYTE_2_3_3_REV", GL_UNSIGNED_BYTE_2_3_3_REV},
                {"GL_UNSIGNED_SHORT_5_6_5", GL_UNSIGNED_SHORT_5_6_5},
                {"GL_UNSIGNED_SHORT_5_6_5_REV", GL_UNSIGNED_SHORT_5_6_5_REV},
                {"GL_UNSIGNED_SHORT_4_4_4_4", GL_UNSIGNED_SHORT_4_4_4_4},
                {"GL_UNSIGNED_SHORT_4_4_4_4_REV", GL_UNSIGNED_SHORT_4_4_4_4_REV},
                {"GL_UNSIGNED_SHORT_5_5_5_1", GL_UNSIGNED_SHORT_5_5_5_1},
                {"GL_UNSIGNED_SHORT_1_5_5_5_REV", GL_UNSIGNED_SHORT_1_5_5_5_REV},
                {"GL_UNSIGNED_INT_8_8_8_8", GL_UNSIGNED_INT_8_8_8_8},
                {"GL_UNSIGNED_INT_8_8_8_8_REV", GL_UNSIGNED_INT_8_8_8_8_REV},
                {"GL_UNSIGNED_INT_10_10_10_2", GL_UNSIGNED_INT_10_10_10_2},
                {"GL_UNSIGNED_INT_2_10_10_10_REV", GL_UNSIGNED_INT_2_10_10_10_REV},
                {NULL,-1}
        };


enumCatagory catagories[] =
        {
                { "internal_formats", internal_formats },
                { "pixel_formats", pixel_formats},
                { "data_types", data_types},
                { NULL, NULL }
        };


void enumValues(const char *catagory, void (*enumFunc)(const char *Name, int Value))
{
    int c;
    for (c=0; catagories[c].name != NULL && strcmp(catagory, catagories[c].name) != 0; c++);
    if (catagories[c].name == NULL) return;

    int i;
    for (i=0; catagories[c].entries[i].name != NULL; i++) enumFunc(catagories[c].entries[i].name, catagories[c].entries[i].value);
}

void ClearVars(vert4 *color, float depth)
{
	clearColor = *color;
	clearDepth = depth;
}

int viewX;
int viewY;
int viewW;
int viewH;


void Viewport(int x, int y, int w, int h)
{

	//if (viewX == x && viewY == y && viewW == w && viewH == h) return;

	viewX = x;
	viewY = y;
	viewW = w;
	viewH = h;

	glViewport(viewX,viewY,viewW, viewH);
}

void ViewMatrix(double matrix[16])
{
	for (int i=0; i<16; i++) viewMatrix[i] = matrix[i];

	glMatrixMode(GL_MODELVIEW);
	glLoadMatrixd(viewMatrix);
}

void ProjMatrix(double matrix[16])
{
	for (int i=0; i<16; i++) projMatrix[i] = matrix[i];
}

void BeginSceen(void)
{

	//printf("r:%f g:%f b:%f a:%f", clearColor.w, clearColor.x, clearColor.y, clearColor.z);

	//glClearColor(clearColor.w, clearColor.y, clearColor.z, clearColor.x);
	glClearColor(clearColor.x, clearColor.y, clearColor.z, clearColor.w);

	glClearDepth(clearDepth);

	glBlendFunc(GL_SRC_ALPHA, GL_ONE_MINUS_SRC_ALPHA);
	glEnable(GL_BLEND);
	glDisable(GL_COLOR_MATERIAL);

	glMatrixMode(GL_PROJECTION);
	glLoadMatrixd(projMatrix);

	glEnable(GL_DEPTH_TEST);
	//glDepthFunc(GL_LEQUAL);

	glEnable (GL_LIGHTING);
	glEnable (GL_LIGHT0);
	glEnable (GL_NORMALIZE);
	glEnable (GL_BLEND);
	//glEnable (GL_COLOR_MATERIAL);
	glEnable (GL_TEXTURE_2D);


	glEnableClientState(GL_VERTEX_ARRAY);
	glEnableClientState(GL_NORMAL_ARRAY);
	//glEnableClientState(GL_COLOR_ARRAY);
	glEnableClientState(GL_TEXTURE_COORD_ARRAY);


	glClear(GL_COLOR_BUFFER_BIT | GL_DEPTH_BUFFER_BIT);
}

void Ortho(int w, int h)
{
    glMatrixMode( GL_PROJECTION );
    glLoadIdentity();
    glOrtho( 0, w, 0, h, -1, 1 );

    glMatrixMode( GL_MODELVIEW );
    glLoadIdentity();
}

void BeginSceen3()
{
	glClearColor(clearColor.x,clearColor.y, clearColor.z, clearColor.w);
    Error("glClearColor");
	glClearDepth(clearDepth);
    Error("glClearDepth");

	glEnable(GL_DEPTH_TEST);
    Error("glEnable(GL_DEPTH_TEST)");

    glBlendFunc(GL_SRC_ALPHA, GL_ONE_MINUS_SRC_ALPHA);
    Error("glBlendFunc");
    glEnable(GL_BLEND);
    Error("glEnable(GL_BLEND)");

    glDisable(GL_CULL_FACE);
    Error("glDisable(GL_CULL_FACE)");


    /*

		glDisable(GL_COLOR_MATERIAL);
		error("glDisable(GL_COLOR_MATERIAL)");

		glMatrixMode(GL_PROJECTION);
		error("glMatrixMode(GL_PROJECTION)");

		glLoadMatrixd(projMatrix);
		error("glLoadMatrixd(projMatrix)");

		glEnable(GL_DEPTH_TEST);
		error("glEnable(GL_DEPTH_TEST)");
		//glDepthFunc(GL_LEQUAL);

		glEnable (GL_LIGHTING);
		error("glEnable (GL_LIGHTING)");
		glEnable (GL_LIGHT0);
		error("glEnable (GL_LIGHT0)");
		glEnable (GL_NORMALIZE);
		error("glEnable (GL_NORMALIZE)");

		glEnable(GL_CULL_FACE);
		error("glEnable(GL_CULL_FACE)");

		glEnable (GL_BLEND);
		error("glEnable (GL_BLEND)");

		glEnable (GL_TEXTURE_2D);
		Error("glEnable (GL_TEXTURE_2D)");
		*/

		glClear(GL_COLOR_BUFFER_BIT | GL_DEPTH_BUFFER_BIT);
}


void BeginSceen(bool UseTexture)
{

	//printf("r:%f g:%f b:%f a:%f", clearColor.w, clearColor.x, clearColor.y, clearColor.z);

	glClearColor(clearColor.x,clearColor.y, clearColor.z, clearColor.w);
    Error("glClearColor");
	glClearDepth(clearDepth);
    Error("glClearDepth");

	glBlendFunc(GL_SRC_ALPHA, GL_ONE_MINUS_SRC_ALPHA);
    Error("glBlendFunc");
	glEnable(GL_BLEND);
    Error("glEnable(GL_BLEND)");
	glDisable(GL_COLOR_MATERIAL);
    Error("glDisable(GL_COLOR_MATERIAL)");

	glMatrixMode(GL_PROJECTION);
    Error("glMatrixMode(GL_PROJECTION)");

	glLoadMatrixd(projMatrix);
    Error("glLoadMatrixd(projMatrix)");

	glEnable(GL_DEPTH_TEST);
    Error("glEnable(GL_DEPTH_TEST)");
	//glDepthFunc(GL_LEQUAL);

	glEnable (GL_LIGHTING);
    Error("glEnable (GL_LIGHTING)");
	glEnable (GL_LIGHT0);
    Error("glEnable (GL_LIGHT0)");
	glEnable (GL_NORMALIZE);
    Error("glEnable (GL_NORMALIZE)");

	glEnable(GL_CULL_FACE);
    Error("glEnable(GL_CULL_FACE)");

	if (UseTexture)
	{
		glEnable (GL_BLEND);
        Error("glEnable (GL_BLEND)");

		glEnable (GL_TEXTURE_2D);
        Error("glEnable (GL_TEXTURE_2D)");

	} else
	{
		glEnable (GL_COLOR_MATERIAL);
        Error("glEnable (GL_COLOR_MATERIAL)");

	}

	glEnableClientState(GL_VERTEX_ARRAY);
    Error("glEnableClientState(GL_VERTEX_ARRAY)");

	glEnableClientState(GL_NORMAL_ARRAY);
    Error("glDisable(GL_COLOR_MATERIAL)");

	//glEnableClientState(GL_COLOR_ARRAY);
	glEnableClientState(GL_TEXTURE_COORD_ARRAY);
    Error("glEnableClientState(GL_TEXTURE_COORD_ARRAY)");



	glClear(GL_COLOR_BUFFER_BIT | GL_DEPTH_BUFFER_BIT);
    Error("glClear(GL_COLOR_BUFFER_BIT | GL_DEPTH_BUFFER_BIT)");
}


void EndSceen(void)
{
	glFinish();
}

void _DrawBuffer(vertex *Buffer)
{
	glVertexPointer( 4, GL_DOUBLE, sizeof(vertex), Buffer);

	glNormalPointer(GL_DOUBLE, sizeof(vertex), ((char *) Buffer) + sizeof(vert4));

	glColorPointer( 4, GL_DOUBLE, sizeof(vertex), ((char *) Buffer) + sizeof(vert4)+sizeof(vert3));

	glTexCoordPointer( 2, GL_DOUBLE, sizeof(vertex), ((char *) Buffer) + sizeof(vert4)*2+sizeof(vert3));

}

void DrawBufferLines(vertex *Buffer, int Count, int *Index)
{
	_DrawBuffer(Buffer);
	glDrawElements(GL_LINES, Count, GL_UNSIGNED_INT, Index);
	//glFinish();
}

void DrawBufferTriangles(vertex *Buffer, int Count, int *Index)
{
/*
	for (int i=0; i<Count; i++)
	{
		printf("vert %d\n", i);
		printf("coord:  %f %f %f %f\n", Buffer[i].coord.x, Buffer[i].coord.y, Buffer[i].coord.z, Buffer[i].coord.w);
		printf("norm:   %f %f %f\n", Buffer[i].norm.x, Buffer[i].norm.y, Buffer[i].norm.z);
		printf("color:  %f %f %f %f\n", Buffer[i].color.x, Buffer[i].color.y, Buffer[i].color.z, Buffer[i].color.w);
		printf("tel: %f %f\n", Buffer[i].tel.x, Buffer[i].tel.y);

	}
*/

	_DrawBuffer(Buffer);
	glDrawElements(GL_TRIANGLES, Count, GL_UNSIGNED_INT, Index);
	//glDrawArrays(GL_TRIANGLES, 0, Count);
	//glFinish();
}

void DrawArrays(int Offset, int Length)
{
	glDrawArrays(GL_TRIANGLES, Offset, Length);
}

void DrawArraysPoints(int Offset, int Length)
{
    glDrawArrays(GL_POINTS, Offset, Length);
}

void DrawArraysStrip(int Offset, int Length)
{
    glDrawArrays(GL_TRIANGLE_STRIP, Offset, Length);
}

void DrawArraysLines(int Offset, int Length)
{
	glDrawArrays(GL_LINES, Offset, Length);
}

void DrawElements(int Offset, int Length)
{
    glDrawElements(GL_TRIANGLES, Length , GL_UNSIGNED_INT, (const void *) (long) (Offset*4));
}

void DrawElementsStrip(int Offset, int Length)
{
    glDrawElements(GL_TRIANGLE_STRIP, Length, GL_UNSIGNED_INT, (const void *) (long) (Offset*4));
}

void DrawElementsLines(int Offset, int Length)
{
    glDrawElements(GL_LINES, Length, GL_UNSIGNED_INT, (const void *) (long) (Offset*4));
}

/*
 	 GLAPI void GLAPIENTRY glGenTEXTUREs( GLsizei n, GLuint *TEXTUREs );

GLAPI void GLAPIENTRY glDeleteTEXTUREs( GLsizei n, const GLuint *TEXTUREs);

GLAPI void GLAPIENTRY glBindTexture( GLenum target, GLuint TEXTURE );

 */

uint CreateTexture(int Width, int Height)
{
	//glEnable (GL_TEXTURE_2D);
	//Error("glEnable (GL_TEXTURE_2D);\n");

	GLuint t[1];
	glGenTextures(1, t);
    Error("glGenTextures Error\n");

    //glActiveTexture((GLuint) t[0]+ GL_TEXTURE0);
    glBindTexture(GL_TEXTURE_2D, t[0]);
    Error("glBindTexture Error\n");

	//void *m = new char[Width*Height*4];


	glTexImage2D( GL_TEXTURE_2D, 0, GL_RGBA,
	                                    Width, Height,
	                                    0, GL_RGBA, GL_UNSIGNED_BYTE,
	                                    NULL);
    Error("glTexImage2D Error\n");

	//delete [] (char *) m;

	glTexParameteri( GL_TEXTURE_2D, GL_TEXTURE_MAG_FILTER, GL_NEAREST);
    Error("glTexParameteri Error\n");
	glTexParameteri( GL_TEXTURE_2D, GL_TEXTURE_MIN_FILTER, GL_NEAREST);
    Error("glTexParameteri Error\n");

	return (uint)t[0];
}

uint CreateTexture2(int Width, int Height, int internal_format, int format, int type)
{
    //glEnable (GL_TEXTURE_2D);
    //Error("glEnable (GL_TEXTURE_2D);\n");

    GLuint t[1];
    glGenTextures(1, t);
    Error("glGenTextures Error\n");

    //glActiveTexture((GLuint) t[0]+ GL_TEXTURE0);
    glBindTexture(GL_TEXTURE_2D, t[0]);
    Error("glBindTexture Error\n");

    //void *m = new char[Width*Height*4];

    glTexImage2D( GL_TEXTURE_2D, 0, internal_format,
                  Width, Height,
                  0, format, type,
                  NULL);
    Error("glTexImage2D Error\n");

    //delete [] (char *) m;

    glTexParameteri( GL_TEXTURE_2D, GL_TEXTURE_MAG_FILTER, GL_NEAREST);
    Error("glTexParameteri Error\n");
    glTexParameteri( GL_TEXTURE_2D, GL_TEXTURE_MIN_FILTER, GL_NEAREST);
    Error("glTexParameteri Error\n");

    return (uint)t[0];
}

void WrapMode(uint Texture, int xMode, int yMode)
{
    glTexParameteri( GL_TEXTURE_2D, GL_TEXTURE_WRAP_S, xMode);
    Error("glTexParameteri Error\n");
    glTexParameteri( GL_TEXTURE_2D, GL_TEXTURE_WRAP_T, yMode);
    Error("glTexParameteri Error\n");

}

void DestroyTexture(uint TEXTURE)
{
	GLuint t[1];
	t[0] = (GLuint) TEXTURE;
	glDeleteTextures(1, t);

    Error("DestroyTEXTURE Error\n");


}

void GetPixels(uint TEXTURE, void *Mem)
{
	SelectTexture(TEXTURE);
	glGetTexImage( GL_TEXTURE_2D, 0,
	                                     GL_RGBA, GL_UNSIGNED_BYTE,
	                                     Mem);

    Error("GetPixels Error\n");

}

void GetPixels2(uint TEXTURE, int format, int type, void *Mem)
{
    SelectTexture(TEXTURE);
    glGetTexImage( GL_TEXTURE_2D, 0,
                   format, type,
                   Mem);

    Error("GetPixels Error\n");

}


int q1[] = { GL_COLOR_INDEX, GL_RGB, GL_BGR, GL_RGBA, GL_BGRA, -1};
int q2[] = {GL_UNSIGNED_BYTE, GL_BYTE, GL_BITMAP, GL_UNSIGNED_SHORT, GL_SHORT, GL_UNSIGNED_INT, GL_INT, GL_FLOAT, GL_UNSIGNED_BYTE_3_3_2,
            GL_UNSIGNED_BYTE_2_3_3_REV, GL_UNSIGNED_SHORT_5_6_5, GL_UNSIGNED_SHORT_5_6_5_REV, GL_UNSIGNED_SHORT_4_4_4_4,
            GL_UNSIGNED_SHORT_4_4_4_4_REV, GL_UNSIGNED_SHORT_5_5_5_1, GL_UNSIGNED_SHORT_1_5_5_5_REV, GL_UNSIGNED_INT_8_8_8_8,
            GL_UNSIGNED_INT_8_8_8_8_REV, GL_UNSIGNED_INT_10_10_10_2, GL_UNSIGNED_INT_2_10_10_10_REV, -1};


void DrawFramebuffer(void *data, int width, int height)
{
    //glDrawPixels(width,height, GL_RGBA8, GL_UNSIGNED_INT_8_8_8_8, data);

    /*
    printf("a\n");
    glDrawPixels(width,height, GL_RGBA, GL_UNSIGNED_INT_8_8_8_8, data);
    Error("DrawFramebuffer Error\n");

    printf("b\n");
    glDrawPixels(width,height, GL_BGRA, GL_UNSIGNED_INT_8_8_8_8, data);
    error("DrawFramebuffer Error\n");
    */

    for (int i1=0; q1[i1] != -1; i1++)
    {
        for (int i2=0; q2[i2] != -1; i2++)
        {

            //glRasterPos2i(0,0);
            glDrawPixels(width,height, q1[i1], q2[i2], data);
            if (glGetError() == GL_NO_ERROR) printf("%d %d\n", i1, i2);

        }
    }
}

void SetPixels(uint TEXTURE, int Width, int Height, void *Mem)
{
    SelectTexture(TEXTURE);
    glTexImage2D( GL_TEXTURE_2D, 0, GL_RGBA,
                  Width, Height,
                  0, GL_RGBA, GL_UNSIGNED_BYTE,
                  Mem);

    Error("SetPixels2 Error\n");
}


void SetPixels2(uint TEXTURE, int Width, int Height, int internal_format, int format, int type, void *Mem)
{
	SelectTexture(TEXTURE);
	glTexImage2D( GL_TEXTURE_2D, 0, internal_format,
		                                    Width, Height,
		                                    0, format, type,
											Mem);

    Error("SetPixels2 Error\n");
}

uint Texture0()
{
	return GL_TEXTURE0;
}

void SelectTexture(uint TEXTURE)
{
	glBindTexture(GL_TEXTURE_2D, (GLuint) TEXTURE);
	//glActiveTexture((GLuint) TEXTURE + GL_TEXTURE0);

    Error("SelectTexture Error\n");
}

uint fb;
uint depth_rb;

void BeginRenderToTexture(uint TEXTURE, int w, int h)
{

	SelectTexture(TEXTURE);
/*
	int w,h;

	glGetTexParameteriv(GL_TEXTURE_2D, GL_TEXTURE_WIDTH, &w);
	glGetTexParameteriv(GL_TEXTURE_2D, GL_TEXTURE_HEIGHT, &h);
*/
	//printf("render texture size = (%d,%d)\n",(int)w,(int)h);

	glGenFramebuffers(1, &fb);
    Error("EndRenderToTexture:glGenFramebuffers Error\n");

	glBindFramebuffer(GL_FRAMEBUFFER, fb);
    Error("EndRenderToTexture:BindFrameBuffer Error\n");

	//Attach 2D TEXTURE to this FBO
	glFramebufferTexture2D(GL_FRAMEBUFFER, GL_COLOR_ATTACHMENT0, GL_TEXTURE_2D, TEXTURE, 0);
    Error("EndRenderToTexture:glFramebufferTexture2D Error\n");

	//-------------------------
	glGenRenderbuffers(1, &depth_rb);
    Error("EndRenderToTexture:glGenRenderbuffers Error\n");

    glBindRenderbuffer(GL_RENDERBUFFER, depth_rb);
    Error("EndRenderToTexture:glBindRenderbuffer Error\n");

    glRenderbufferStorage(GL_RENDERBUFFER, GL_DEPTH_COMPONENT24, (int)w, (int)h);
    Error("EndRenderToTexture:glRenderbufferStorage Error\n");
	//-------------------------
	//Attach depth buffer to FBO
	glFramebufferRenderbuffer(GL_FRAMEBUFFER, GL_DEPTH_ATTACHMENT, GL_RENDERBUFFER, depth_rb);
    Error("EndRenderToTexture:glFramebufferRenderbuffer Error\n");

    //-------------------------
	//Does the GPU support current FBO configuration?
	GLenum status;
	status = glCheckFramebufferStatus(GL_FRAMEBUFFER);

	if (status != GL_FRAMEBUFFER_COMPLETE)
		{
			const char *err;

			if (status == GL_FRAMEBUFFER_UNDEFINED) err = "GL_FRAMEBUFFER_UNDEFINED";
			else if (status == GL_FRAMEBUFFER_INCOMPLETE_ATTACHMENT) err = "GL_FRAMEBUFFER_INCOMPLETE_ATTACHMENT";
			else if (status == GL_FRAMEBUFFER_INCOMPLETE_MISSING_ATTACHMENT) err = "GL_FRAMEBUFFER_INCOMPLETE_MISSING_ATTACHMENT";
			else if (status == GL_FRAMEBUFFER_INCOMPLETE_DRAW_BUFFER) err = "GL_FRAMEBUFFER_INCOMPLETE_DRAW_BUFFER";
			else if (status == GL_FRAMEBUFFER_INCOMPLETE_READ_BUFFER) err = "GL_FRAMEBUFFER_INCOMPLETE_READ_BUFFER";
			else if (status == GL_FRAMEBUFFER_UNSUPPORTED) err = "GL_FRAMEBUFFER_UNSUPPORTED";
			else if (status == GL_FRAMEBUFFER_INCOMPLETE_MULTISAMPLE) err = "GL_FRAMEBUFFER_INCOMPLETE_MULTISAMPLE";
			else if (status == GL_FRAMEBUFFER_INCOMPLETE_MULTISAMPLE) err = "GL_FRAMEBUFFER_INCOMPLETE_MULTISAMPLE";
			else if (status == GL_FRAMEBUFFER_INCOMPLETE_LAYER_TARGETS) err = "GL_FRAMEBUFFER_INCOMPLETE_LAYER_TARGETS";
			else err = "unknown";

			printf("BeginRenderToTexture Error(%s)\n", err);
		}
}

bool SelectBuffer(int Buffer, bool read)
{
    if (read) glReadBuffer(Buffer); else glDrawBuffer(Buffer);

    int e = Error("SelectBuffer Error\n");
    return e == GL_NO_ERROR;
}

bool ReadPixels(int x, int y, int width, int height, GLenum format, GLenum type, GLvoid * data)
{
    glReadPixels(x,y,width,height,format, type, data);
    int e = Error("ReadPixels Error\n");
    return e == GL_NO_ERROR;
}

bool RasterPos(double x,double y, double z, double w)
{
    glRasterPos4d(x,y,z,w);
    int e = Error("RasterPos Error\n");
    return e == GL_NO_ERROR;
}

bool WindowPos(double x,double y, double z)
{
    glWindowPos3d(x,y,z);
    int e = Error("WindowPos Error\n");
    return e == GL_NO_ERROR;
}


bool DrawPixels(int width, int height, GLenum format, GLenum type, GLvoid * data)
{
    glDrawPixels(width,height,format, type, data);
    int e = Error("DrawPixels Error\n");

    return e == GL_NO_ERROR;
}


void EndRenderToTexture(void)
{
	glDeleteRenderbuffers(1, &depth_rb);
    Error("EndRenderToTexture:glDeleteRenderbuffer Error\n");

	//Bind 0, which means render to back buffer, as a result, fb is unbound
	glBindFramebuffer(GL_FRAMEBUFFER, 0);
    Error("EndRenderToTexture:glBindFramebuffer Error\n");

	glDeleteFramebuffers(1, &fb);

    Error("EndRenderToTexture:glDeleteFramebuffer Error\n");
}

void DrawBuffer(int Buffer)
{
	glDrawBuffer(Buffer);
	char msg[1024];

	sprintf(msg,"DrawBuffer Buf = %d", Buffer);
    Error(msg);
}

void LoadMatrix(uint Program, char *name, double *Matrix)
{
	float a[16];

	for (int i=0; i<16; i++) a[i] = (float) Matrix[i];

	int mloc = glGetUniformLocation(Program, name);
	glUniformMatrix4fv(mloc, 1, GL_FALSE, a);

}

void EnableTexture2D()
{
	glEnable(GL_TEXTURE_2D);
}

void Flush(void)
{
    glFlush();
    Error("glFlush");
}

void Finish(void)
{
    glFinish();
    Error("glFinish");
}

void Finish(void);
