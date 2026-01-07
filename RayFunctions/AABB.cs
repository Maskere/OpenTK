using OpenTK.Mathematics;
namespace Practice;

public struct AABB{
    public Vector3 Min;
    public Vector3 Max;

    public AABB(Vector3 min, Vector3 max){
        Min = min;
        Max = max;
    }

    public static AABB CreateBoundingBox(List<Triangle> triangles){
        if(triangles == null || triangles.Count == 0){
            return new AABB(Vector3.Zero, Vector3.Zero);
        }

        Vector3 min = triangles[0].A;
        Vector3 max = triangles[0].A;

        foreach(Triangle tri in triangles){
            min = Vector3.ComponentMin(min,tri.A);
            max = Vector3.ComponentMax(max,tri.A);

            min = Vector3.ComponentMin(min,tri.B);
            max = Vector3.ComponentMax(max,tri.B);

            min = Vector3.ComponentMin(min,tri.C);
            max = Vector3.ComponentMax(max,tri.C);
        }

        return new AABB(min,max);
    }

    public bool Intersects(Ray ray){
        const float epsilon = 1e-6f;

        float tMin = float.MinValue;
        float tMax = float.MaxValue;

        for(int i = 0; i < 3; i++){
            float rayOrigin = ray.Origin[i];
            float rayDirection = ray.Direction[i];
            float minBound = Min[i];
            float maxBound = Max[i];

            if(Math.Abs(rayDirection) < epsilon){
                if(rayOrigin < minBound || rayOrigin > maxBound){
                    return false;
                }
            }
            else{
                float t1 = (minBound - rayOrigin) / rayDirection;
                float t2 = (maxBound - rayOrigin) / rayDirection;

                if(t1>t2){
                    (t1,t2) = (t2,t1);
                }

                tMin = Math.Max(tMin, t1);
                tMax = Math.Min(tMax, t2);

                if(tMin > tMax){
                    return false;
                }
            }
        }

        if(tMax < 0.0f){
            return false;
        }

        return true;
    }

    public float GetintersectionDistance(Ray ray){
        const float epsilon = 1e-6f;

        float tMin = float.MinValue;
        float tMax = float.MaxValue;

        for(int i = 0; i < 3; i++){
            float rayOrigin = ray.Origin[i];
            float rayDirection = ray.Direction[i];
            float minBound = Min[i];
            float maxBound = Max[i];

            if(Math.Abs(rayDirection) < epsilon){
                if(rayOrigin < minBound || rayOrigin > maxBound){
                    return float.MaxValue;
                }
            }
            else{
                float t1 = (minBound - rayOrigin) / rayDirection;
                float t2 = (maxBound - rayOrigin) / rayDirection;

                if(t1>t2){
                    (t1,t2) = (t2,t1);
                }

                tMin = Math.Max(tMin, t1);
                tMax = Math.Min(tMax, t2);

                if(tMin > tMax || tMax < 0.0f){
                    return float.MaxValue;
                }
            }
        }

        return Math.Max(0.0f, tMin);
    }
}
