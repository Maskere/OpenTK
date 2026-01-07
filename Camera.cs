using OpenTK.Mathematics;

namespace Practice {
    public class Camera{
        private static Camera instance = new();
        public static Camera Instance {get => instance;}
        private Vector3 front = -Vector3.UnitZ;
        private Vector3 up = Vector3.UnitY;
        private Vector3 right = Vector3.UnitX;
        private Quaternion rotation;

        // private float pitch;
        private float fov = MathHelper.PiOver2;

        private Camera(){
        }

        public Camera(Vector3 startPos, float aspectRatio,Quaternion rotation){
            Position = startPos;
            AspectRatio = aspectRatio;
            fov = 45;
            this.rotation = rotation;
            UpdateVectors();
        }

        public Vector3 Position {get;set;}
        public Quaternion Rotation {
            get => rotation;
            set{
                rotation = value;
                UpdateVectors();
            }
        }
        public float AspectRatio {private get; set;}

        public Vector3 Front{
            get => front;
        }

        public Vector3 Right{
            get => right;
        }

        public Vector3 Up{
            get => up;
        }

        public float Fov{
            get => MathHelper.RadiansToDegrees(fov);
            set{
                float angle = MathHelper.Clamp(value, 1f,90f);
                fov = MathHelper.DegreesToRadians(angle);
            }
        }

        public Matrix4 GetViewMatrix(){
            return Matrix4.LookAt(Position, Position + front, up);
        }

        public Matrix4 GetProjectionMatrix(){
            return Matrix4.CreatePerspectiveFieldOfView(fov, AspectRatio, 0.01f,100f);
        }

        public void UpdateVectors(){
            front = Vector3.Normalize(Vector3.Transform(-Vector3.UnitZ, Rotation));
            right = Vector3.Normalize(Vector3.Transform(Vector3.UnitX, Rotation));
            up = Vector3.Normalize(Vector3.Transform(Vector3.UnitY, Rotation));
        }

        public void Setup(){
            float pitchRad = MathHelper.DegToRad * -10;
            float yawRad = MathHelper.DegToRad * 135;
            Quaternion camRotX = Quaternion.FromAxisAngle(Vector3.UnitX,pitchRad);
            Quaternion camRotY = Quaternion.FromAxisAngle(Vector3.UnitY,yawRad);
            Quaternion finalRot = camRotY * camRotX;

            Position = new (5,4,-5);
            Rotation = finalRot;
            Fov = 60;
        }
    }
}
