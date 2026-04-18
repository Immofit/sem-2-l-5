using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace sem_2._5
{
    public class Calc
    {
        public const double G = 10.0;
        public const double TimeStep = 0.1;

        

        public List<Planet> _planets = new List<Planet>();
        public Random _rnd = new Random();

        public void InitializeValues(int bodyCount, int width, int height)
        {
            _planets.Clear();
            for (int i = 0; i < bodyCount; i++)
            {
                double m = _rnd.NextDouble() * 5.0 + 0.1;
                double x = _rnd.NextDouble() * width;
                double y = _rnd.NextDouble() * height;
                double vx = (_rnd.NextDouble() * 4) - 2;
                double vy = (_rnd.NextDouble() * 4) - 2;
                Color c = Color.FromArgb(_rnd.Next(100, 255), _rnd.Next(100, 255), _rnd.Next(100, 255));
                _planets.Add(new Planet(m, x, y, vx, vy, c));
            }
        }

        public List<Planet> GetPlanets() => _planets;

        public double Distance(double x1, double y1, double x2, double y2)
        {
            return Math.Sqrt(Math.Pow(x2 - x1, 2) + Math.Pow(y2 - y1, 2));
        }

        public double ForceX(double dist, double x1, double x2, double m1, double m2)
        {
            if (dist == 0) return 0;
            double f = (G * m1 * m2) / (dist * dist);
            return f * (x2 - x1) / dist;
        }

        public double ForceY(double dist, double y1, double y2, double m1, double m2)
        {
            if (dist == 0) return 0;
            double f = (G * m1 * m2) / (dist * dist);
            return f * (y2 - y1) / dist;
        }

        public void CalculateForces()
        {
            foreach (var p in _planets) { p.Fx = 0; p.Fy = 0; }

            for (int i = 0; i < _planets.Count; i++)
            {
                for (int j = i + 1; j < _planets.Count; j++)
                {
                    var p1 = _planets[i];
                    var p2 = _planets[j];
                    double dist = Distance(p1.X, p1.Y, p2.X, p2.Y);
                    if (dist < 5.0) dist = 5.0;

                    double fx = ForceX(dist, p1.X, p2.X, p1.Mass, p2.Mass);
                    double fy = ForceY(dist, p1.Y, p2.Y, p1.Mass, p2.Mass);

                    p1.Fx += fx;
                    p1.Fy += fy;
                    p2.Fx -= fx;
                    p2.Fy -= fy;
                }
            }
        }

        public void UpdatePositions(bool recordTrajectory)
        {
            foreach (var p in _planets)
            {
                double ax = p.Fx / p.Mass;
                double ay = p.Fy / p.Mass;

                p.Vx += ax * TimeStep;
                p.Vy += ay * TimeStep;

                p.X += p.Vx * TimeStep;
                p.Y += p.Vy * TimeStep;

                if (recordTrajectory)
                {
                    p.Trajectory.Add(new PointF((float)p.X, (float)p.Y));
                    if (p.Trajectory.Count > 200)
                        p.Trajectory.RemoveAt(0);
                }
            }
        }

        public void UpdateValuesFromSettings(List<double> M, List<double> Vx, List<double> Vy, List<double> X, List<double> Y)
        {
            for (int i = 0; i < _planets.Count; i++)
            {
                if (i < M.Count)
                    _planets[i].Mass = M[i];
                if (i < X.Count)
                    _planets[i].X = X[i];
                if (i < Y.Count)
                    _planets[i].Y = Y[i];
                if (i < Vx.Count)
                    _planets[i].Vx = Vx[i];
                if (i < Vy.Count)
                    _planets[i].Vy = Vy[i];
                _planets[i].Trajectory.Clear();
            }
        }
    }
}
