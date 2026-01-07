using OpenTK.Mathematics;

namespace Practice{
    public struct Ray{
        public Vector3 Origin {get;}
        public Vector3 Direction {get;}
        public float Length {get;}

        public Ray(Vector3 origin, Vector3 direction){
            Origin = origin;
            Direction = Vector3.Normalize(direction);
        }

        public Vector3 GetPoint(float distance){
            return Origin + (Direction * distance);
        }

        public Vector3? TriangleIntersect(Triangle triangle){
            const float epsilon = 0.0000001f;

            Vector3 edge1 = triangle.B - triangle.A;
            Vector3 edge2 = triangle.C - triangle.A;
            Vector3 rayCrossE2 = Vector3.Cross(Direction,edge2);

            float det = Vector3.Dot(edge1, rayCrossE2);

            if(det > -epsilon && det < epsilon){
                return null;
            }

            float invDet = 1.0f/det;

            Vector3 s = Origin - triangle.A;

            float u = invDet * Vector3.Dot(s, rayCrossE2);

            if(u < 0f || u > 1f){
                return null;
            }

            Vector3 sCrossE1 = Vector3.Cross(s,edge1);

            float v = invDet * Vector3.Dot(Direction, sCrossE1);

            if(v < 0f || u + v > 1f){
                return null;
            }

            float t = invDet * Vector3.Dot(edge2, sCrossE1);

            if(t > epsilon){
                return Origin + Direction * t;
            }
            else{
                return null;
            }
        }

        public bool SphereIntersect(Vector3 sphereCenter, float radius, out float t){
            float b = 2 * Vector3.Dot(Direction, (Origin - sphereCenter));
            float c = Vector3.Dot((Origin - sphereCenter),(Origin - sphereCenter)) - (radius * radius);
            float discriminant = b * b - 4 * c;

            if(discriminant < 0){
                t = float.MaxValue;
                return false;
            }

            float sqrtDisc = MathF.Sqrt(discriminant);

            float t0 = (-b - sqrtDisc) / 2f;
            float t1 = (-b + sqrtDisc) / 2f;

            t = float.MaxValue;

            if(t0 > 0.001f){
                t = t0;
            }
            else if(t1 > 0.001f){
                t =  t1;
            }

            if(t == float.MaxValue){
                return false;
            }

            return true;
        }

        public bool PlaneIntersect(Vector3 planePoint, Vector3 planeNormal, out float t){
            float DirPlaneNormalAngle = Vector3.Dot(Direction, planeNormal);

            if(MathF.Abs(DirPlaneNormalAngle) < 0.0001f){
                t = float.MaxValue;
                return false;
            }

            Vector3 planeToOrigin = planePoint - Origin;
            float numer = Vector3.Dot(planeToOrigin, planeNormal);

            t = numer / DirPlaneNormalAngle;

            if(t > 0.001f){
                return true;
            }
            else{
                t = float.MaxValue;
                return false;
            }
        }
    }
}
