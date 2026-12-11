using OpenTK.Graphics.OpenGL4;
using System;
using System.Collections.Generic;
using System.Text;

namespace Pacman
{
    public class Shader : IDisposable
    {
        int Handle;

        public Shader(string vertexPath, string fragmentPath)
        {
            string vertexSource = File.ReadAllText(vertexPath);
            string fragmentSource = File.ReadAllText(fragmentPath);

            // 2. Create OpenGL shader objects
            int vertexShader = GL.CreateShader(ShaderType.VertexShader);
            int fragmentShader = GL.CreateShader(ShaderType.FragmentShader);

            // 3. Give source code to OpenGL
            GL.ShaderSource(vertexShader, vertexSource);
            GL.ShaderSource(fragmentShader, fragmentSource);

            // 4. Compile individual shaders
            GL.CompileShader(vertexShader);
            CheckShader(vertexShader);

            GL.CompileShader(fragmentShader);
            CheckShader(fragmentShader);

            // 5. Create shader program
            Handle = GL.CreateProgram();

            // 6. Attach shaders to program
            GL.AttachShader(Handle, vertexShader);
            GL.AttachShader(Handle, fragmentShader);

            // 7. Link them together
            GL.LinkProgram(Handle);
            CheckProgram(Handle);

            // 8. Individual shaders are no longer needed
            GL.DetachShader(Handle, vertexShader);
            GL.DetachShader(Handle, fragmentShader);

            GL.DeleteShader(vertexShader);
            GL.DeleteShader(fragmentShader);
        }

        private void CheckShader(int shader)
        {
            GL.GetShader(shader, ShaderParameter.CompileStatus, out int success);

            if (success == 0)
            {
                string error = GL.GetShaderInfoLog(shader);
                throw new Exception(error);
            }
        }

        private void CheckProgram(int program)
        {
            GL.GetProgram(program, GetProgramParameterName.LinkStatus, out int success);

            if (success == 0)
            {
                string error = GL.GetProgramInfoLog(program);
                throw new Exception(error);
            }
        }

        public void Use()
        {
            GL.UseProgram(Handle);
        }

        public void Dispose()
        {
            GL.DeleteProgram(Handle);
        }
    }
}
