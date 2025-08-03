using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TIFFImageViewer.Model
{
    public class GeoTiffModel
    {
        public double TopLeftLatitude { get; set; }
        public double TopLeftLongitude { get; set; }
        public double PixelSize { get; set; }
        public int Width { get; set; }
        public int Height { get; set; }

        public double CenterLat => TopLeftLatitude - (Height * PixelSize / 2);
        public double CenterLng => TopLeftLongitude + (Width * PixelSize / 2);
    }
}
