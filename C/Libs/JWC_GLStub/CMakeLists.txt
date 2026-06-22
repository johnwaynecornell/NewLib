cmake_minimum_required(VERSION 3.10)
project(JWC_GLStub)

set(CMAKE_CXX_STANDARD 11)

find_package(PkgConfig REQUIRED)
pkg_search_module(X11 REQUIRED gdk-x11-3.0)

INCLUDE_DIRECTORIES(${X11_INCLUDE_DIRS})
LINK_DIRECTORIES(${X11_LIBRARY_DIRS})

# Add other flags to the compiler
#ADD_DEFINITIONS(${GTK3_CFLAGS_OTHER})

add_library(JWC_GLStub SHARED
        Buffer.cpp
        CreateContext_Linux.cpp
        GLStub.cpp
        GLStub.h
        Sampler.cpp Texture3D.cpp)

# Link the target to the GTK+ libraries
TARGET_LINK_LIBRARIES(JWC_GLStub ${X11_LIBRARIES} GL)

#target_include_directories(JWC_GLStub PUBLIC
#        /usr/include/gtk-2.0
#        /usr/lib/x86_64-linux-gnu/gtk-2.0/include
#        /usr/include/gio-unix-2.0
#        /usr/include/cairo
#        /usr/include/pango-1.0
#        /usr/include/gdk-pixbuf-2.0
#        /usr/include/glib-2.0
#        /usr/lib/x86_64-linux-gnu/glib-2.0/include)
#target_link_libraries(JWC_GLStub
#        #gdk-x11-3.0
#        gdk_pixbuf-2.0
#        gobject-2.0
#        glib-2.0
#        GL)