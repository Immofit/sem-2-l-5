using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace sem_2._5
{
    public class Planet
    {
        public double Mass { get; set; }
        public double X { get; set; }
        public double Y { get; set; }
        public double Vx { get; set; }
        public double Vy { get; set; }
        public double Fx { get; set; }
        public double Fy { get; set; }
        public List<PointF> Trajectory { get; set; } = new List<PointF>();
        public Color Color { get; set; }
        public Planet(double mass, double x, double y, double vx, double vy, Color color)
        {
            Mass = mass;
            X = x;
            Y = y;
            Vx = vx;
            Vy = vy;
            Color = color;
        }
    }
}


