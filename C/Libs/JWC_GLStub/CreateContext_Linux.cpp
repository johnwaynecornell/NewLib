#include "GLStub.h"

#include <stdio.h>
#include <stdlib.h>
#include <string.h>
#include <unistd.h>
#include <X11/Xlib.h>
#include <X11/Xutil.h>
#include <GL/gl.h>
#include <GL/glx.h>

#include <gdk/gdk.h>
#include <gdk/gdkx.h>

#define GLX_CONTEXT_MAJOR_VERSION_ARB       0x2091
#define GLX_CONTEXT_MINOR_VERSION_ARB       0x2092
typedef GLXContext (*glXCreateContextAttribsARBProc)(Display*, GLXFBConfig, GLXContext, Bool, const int*);

void ResizeWindow(void *_Display, void *_Window, int width, int height)
{
	XResizeWindow((Display *) _Display, (Window)_Window, width, height);
}

void MoveWindow(void *_Display, void *_Window, int X, int Y)
{
    XMoveWindow((Display *) _Display, (Window)_Window, X, Y);
}


// Helper to check for extension string presence.  Adapted from:
//   http://www.opengl.org/resources/features/OGLextensions/
static bool isExtensionSupported(const char *extList, const char *extension)
{
  const char *start;
  const char *where, *terminator;
  
  /* Extension names should not have spaces. */
  where = strchr(extension, ' ');
  if (where || *extension == '\0')
    return false;

  /* It takes a bit of care to be fool-proof about parsing the
     OpenGL extensions string. Don't be fooled by sub-strings,
     etc. */
  for (start=extList;;) {
    where = strstr(start, extension);

    if (!where)
      break;

    terminator = where + strlen(extension);

    if ( where == start || *(where - 1) == ' ' )
      if ( *terminator == ' ' || *terminator == '\0' )
        return true;

    start = terminator;
  }

  return false;
}

static bool ctxErrorOccurred = false;
static int ctxErrorHandler( Display *dpy, XErrorEvent *ev )
{
    ctxErrorOccurred = true;
    return 0;
}

void *CreateContext(void **_Display, void **_Window, bool Stereo, bool useV2)
{
  // Obsolete - removed to avoid GTK dependency
  fprintf(stderr, "JWC_GLStub: CreateContext is obsolete and removed.\n");
  return NULL;
}

bool GLWindowMessageIteration(void * _Ctx, void *_Display, void *_Window, void (*ExposeProc)(void))
{
    // Obsolete
    return false;
}

void MakeContextCurrent(void *_Display, void *_Window, void *Context)
{
    // Obsolete
}

void SwapBuffers(void *_Display, void *_Window)
{
    // Obsolete
}

void DestroyContext(void *_Display, void *Context)
{
    // Obsolete
}


/*
  printf( "ClearColor\n" );
  //fflush(stdout);
  glClearColor( 0, 0.5, 1, 1 );
  printf( "Clear\n" );
  //fflush(stdout);
  glClear( GL_COLOR_BUFFER_BIT );
  printf( "SwapBuffers\n" );
  //fflush(stdout);
  glXSwapBuffers ( display, win );

  sleep( 1 );

  glClearColor ( 1, 0.5, 0, 1 );
  glClear ( GL_COLOR_BUFFER_BIT );
  glXSwapBuffers ( display, win );

  sleep( 1 );

  glXMakeCurrent( display, 0, 0 );
  glXDestroyContext( display, ctx );

  //XDestroyWindow( display, win );
  //XFreeColormap( display, cmap );
  //XCloseDisplay( display );

  return 0;
}
*/

