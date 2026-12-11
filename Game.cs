using OpenTK.Graphics.OpenGL4;
using OpenTK.Mathematics;
using OpenTK.Windowing.Common;
using OpenTK.Windowing.Desktop;
using OpenTK.Windowing.GraphicsLibraryFramework;
using System;
using System.Collections.Generic;
using System.Text;

namespace Pacman
{
    public class Game : GameWindow
    {
        private Shader shader;

        float[] vertices = {
            -0.5f, -0.5f, 0.0f, //Bottom-left vertex
             0.5f, -0.5f, 0.0f, //Bottom-right vertex
             0.0f,  0.5f, 0.0f  //Top vertex
        };

        int VertexBufferObject;
        int VertexArrayObject;
        private float xPos = 0.0f;
        private float speed = 1.0f;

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
        }

        protected override void OnLoad()
        {
            base.OnLoad();

            GL.ClearColor(0f, 0f, 0f, 1.0f);
            VertexBufferObject = GL.GenBuffer();
            GL.BindBuffer(BufferTarget.ArrayBuffer, VertexBufferObject);
            VertexArrayObject = GL.GenVertexArray();
            GL.BindVertexArray(VertexArrayObject);

            GL.BufferData(BufferTarget.ArrayBuffer, vertices.Length * sizeof(float), vertices, BufferUsageHint.StaticDraw);
            GL.VertexAttribPointer(0, 3, VertexAttribPointerType.Float, false, 3 * sizeof(float), 0);
            GL.EnableVertexAttribArray(0);

            shader = new Shader("Shaders/shader.vert", "Shaders/shader.frag");
        }

        protected override void OnRenderFrame(FrameEventArgs args)
        {
            base.OnRenderFrame(args);

            GL.Clear(ClearBufferMask.ColorBufferBit);

            shader.Use();
            Matrix4 transform = Matrix4.CreateTranslation(xPos, 0.0f, 0.0f);
            shader.SetMatrix4("u_Transform",transform);

            HandleControls(args);

            GL.DrawArrays(PrimitiveType.Triangles, 0, 3);

            SwapBuffers();
        }

        private void HandleControls(FrameEventArgs args)
        {
            if (KeyboardState.IsKeyDown(Keys.Right))
            {
                xPos += speed * (float)args.Time;
            }
            if (KeyboardState.IsKeyDown(Keys.Left))
            {
                xPos -= speed * (float)args.Time;
            }
            if (KeyboardState.IsKeyDown(Keys.Space))
            {
                shader.SetVector4("u_Color",new Vector4(1.0f, 0.0f, 0.0f, 1.0f)); // red
            }
            else
            {
                shader.SetVector4("u_Color", new Vector4((0.529f, 0.808f, 0.922f, 1.0f))); // sky blue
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
