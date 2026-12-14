using OpenTK.Graphics.OpenGL4;
using OpenTK.Mathematics;
using OpenTK.Windowing.Common;
using OpenTK.Windowing.Desktop;
using OpenTK.Windowing.GraphicsLibraryFramework;

namespace Pacman
{
    public class Game : GameWindow
    {
        private Shader shader;

        float[] pacmanVerts = CreatePacManAnimationFrames(
            radius: 0.08f, 
            maxMouthRad: 0.9f
        );
        
        private const int Segments = 32;
        private const int VertsPerFrame = Segments + 2;
        private const int FrameCount = 4;
        
        int VertexBufferObject;
        int VertexArrayObject;
        
        private float xPos = 0.0f;
        private float yPos = 0.0f;
        private int currentFrame = 0;
        private int frameDirection = 1;
        private float animTimer = 0.0f;
        private float rotationAngle = 0.0f;
        private bool isMoving = false;
        private float speed = 0.7f;

        public Game(int width, int height, string title) : base(GameWindowSettings.Default, new NativeWindowSettings() 
        { ClientSize = (width, height), Title = title })
        {
        
        }

        protected override void OnUpdateFrame(FrameEventArgs args)
        {
            base.OnUpdateFrame(args);

            if (KeyboardState.IsKeyDown(Keys.Escape))
            {
                Close();
            }
            
            if (isMoving)
            {
                animTimer += (float)args.Time;
                if (animTimer >= 0.05f)
                {
                    animTimer = 0.0f;
                    currentFrame += frameDirection;
                    
                    if (currentFrame >= FrameCount - 1 || currentFrame <= 0)
                    {
                        frameDirection *= -1;
                    }
                }
            }
        }

        protected override void OnLoad()
        {
            base.OnLoad();

            GL.ClearColor(0f, 0f, 0f, 1.0f);
            VertexBufferObject = GL.GenBuffer();
            GL.BindBuffer(BufferTarget.ArrayBuffer, VertexBufferObject);
            VertexArrayObject = GL.GenVertexArray();
            GL.BindVertexArray(VertexArrayObject);

            GL.BufferData(BufferTarget.ArrayBuffer, pacmanVerts.Length * sizeof(float), pacmanVerts, BufferUsageHint.DynamicDraw);
            GL.VertexAttribPointer(0, 2, VertexAttribPointerType.Float, false, 2 * sizeof(float), 0);
            GL.EnableVertexAttribArray(0);

            shader = new Shader("Shaders/shader.vert", "Shaders/shader.frag");
        }

        protected override void OnRenderFrame(FrameEventArgs args)
        {
            base.OnRenderFrame(args);

            GL.Clear(ClearBufferMask.ColorBufferBit);

            shader.Use();
            Matrix4 transform = Matrix4.CreateRotationZ(rotationAngle) * Matrix4.CreateTranslation(xPos, yPos, 0.0f);
            shader.SetMatrix4("u_Transform",transform);
            shader.SetVector4("u_Color", new Vector4(1.0f, 1.0f, 0.0f, 1.0f));

            HandleControls(args);
            
            GL.DrawArrays(PrimitiveType.TriangleFan, currentFrame * VertsPerFrame, VertsPerFrame);

            SwapBuffers();
        }
        
        public static float[] CreatePacManVertices(float radius, float mouthAngleRad, int segments = 32)
        {
            float[] vertices = new float[(segments + 2) * 2];
    
            // Center point
            vertices[0] = 0f;
            vertices[1] = 0f;

            float startAngle = mouthAngleRad / 2f;
            float endAngle = (MathF.PI * 2f) - (mouthAngleRad / 2f);
            float step = (endAngle - startAngle) / segments;

            for (int i = 0; i <= segments; i++)
            {
                float theta = startAngle + (i * step);
                int index = (i + 1) * 2;
                vertices[index] = radius * MathF.Cos(theta);
                vertices[index + 1] = radius * MathF.Sin(theta);
            }

            return vertices;
        }
        
        public static float[] CreatePacManAnimationFrames(float radius, float maxMouthRad)
        {
            int floatsPerFrame = VertsPerFrame * 2;
            float[] allFrames = new float[FrameCount * floatsPerFrame];

            for (int f = 0; f < FrameCount; f++)
            {
                float t = (float)f / (FrameCount - 1);
                float mouthAngleRad = 0.4f + (t * maxMouthRad);

                float[] singleFrame = CreatePacManVertices(radius, mouthAngleRad, Segments);
                Array.Copy(singleFrame, 0, allFrames, f * floatsPerFrame, floatsPerFrame);
            }

            return allFrames;
        }

        private void HandleControls(FrameEventArgs args)
        {
            isMoving = false;
            
            if (KeyboardState.IsKeyDown(Keys.Right))
            {
                xPos += speed * (float)args.Time;
                rotationAngle = 0.0f;
                isMoving = true;
            }
            if (KeyboardState.IsKeyDown(Keys.Left))
            {
                xPos -= speed * (float)args.Time;
                rotationAngle = MathF.PI;
                isMoving = true;
            }
            if (KeyboardState.IsKeyDown(Keys.Up))
            {
                yPos += speed * (float)args.Time;
                rotationAngle = MathF.PI / 2;
                isMoving = true;
            }

            if (KeyboardState.IsKeyDown(Keys.Down))
            {
                yPos -= speed * (float)args.Time;
                rotationAngle = 3 * MathF.PI / 2;
                isMoving = true;
            }
        }

        protected override void OnFramebufferResize(FramebufferResizeEventArgs e)
        {
            base.OnFramebufferResize(e);

            GL.Viewport(0, 0, e.Width, e.Height);
        }

        public override void Close()
        {
            shader.Dispose();
            base.Close();
        }
    }
}
