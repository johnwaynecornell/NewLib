// MIT License
// Copyright (c) 2024 John W. Cornell
// See LICENSE file in the project root for full license information.
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Lightning
{
    /*
public enum ClipFormat
{
	CF_TEXT             = 1,
	CF_BITMAP           = 2,
	CF_METAFILEPICT     = 3,
	CF_SYLK             = 4,
	CF_DIF              = 5,
	CF_TIFF             = 6,
	CF_OEMTEXT          = 7,
	CF_DIB              = 8,
	CF_PALETTE          = 9,
	CF_PENDATA          = 10,
	CF_RIFF             = 11,
	CF_WAVE             = 12,
	CF_UNICODETEXT      = 13,
	CF_ENHMETAFILE      = 14,
	CF_HDROP            = 15,
	CF_LOCALE           = 16,
	CF_DIBV5            = 17,
	CF_MAX              = 18,
	CF_MAX              = 17,
	CF_MAX              = 15,
	CF_OWNERDISPLAY     = 0x0080,
	CF_DSPTEXT          = 0x0081,
	CF_DSPBITMAP        = 0x0082,
	CF_DSPMETAFILEPICT  = 0x0083,
	CF_DSPENHMETAFILE   = 0x008E
};

"text/plain"
"text/richtext"
"image/x-xbitmap"
"application
"audio/aiff"
"audio/basic"
"audio/wav"
"audio/x-wav"
"image/gif"
"image/pjpeg"
"image/jpeg"
"image/tiff"
"image/x-png"
"image/bmp"
"image/x-jg"
"image/x-emf"
"image/x-wmf"
"video/avi"
"video/mpeg"
"application
"application/octet
"application/octet
"application/pdf"
"application/hta"
"audio/x-aiff"
"audio/x-pn
"image/xbm"
"video/quicktime"
"video/x-msvideo"
"video/x-sgi-movi
"text/html"
"text/xml"
*/

    public class ClipConverter
    {
        public Type ObjectType = null!;
        public int Format;
        public bool ManualFree;

        public delegate Object ToObjectRawDelegate(IntPtr HGLOBAL);
        public delegate Object ToObjectDelegate(byte[] Array);
        public delegate IntPtr FromObjectRawDelegate(Object Source);
        public delegate byte[] FromObjectDelegate(Object Source);

        public ToObjectRawDelegate? ToObjectRaw;
        public ToObjectDelegate? ToObject;
        public FromObjectRawDelegate? FromObjectRaw;
        public FromObjectDelegate? FromObject;
    }

    public interface IClipboard
    {
        List<ClipConverter> Converters
        {
            get;
        }

        bool Open();
        void Close();
        void Empty();
        int Formats
        {
            get;
        }
        Object GetData();
        String FormatName(int Format);
        IntPtr Owner
        {
            get;
        }
        IntPtr WindowWithOpen
        {
            get;
        }
        int ProiorityFormat(int[] Selection);
        bool Available(int Format);
        int RegisterFormat(String Name);
        bool SetData(Object Data);

        uint[] ClipboardFormats
        {
            get;
        }

        Type Retreives
        {
            get;
        }
    }
}
