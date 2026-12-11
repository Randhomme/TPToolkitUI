using HelixToolkit.SharpDX;
using HelixToolkit.SharpDX.Shaders;
using SharpDX.D3DCompiler;
using System.Text;
using ShaderDescription = HelixToolkit.SharpDX.Shaders.ShaderDescription;

namespace TPToolkitUI.Utils
{
    public sealed class MdbMeshEffectsManager : DefaultEffectsManager
    {
        public MdbMeshEffectsManager()
        {
            var pixelShaderBytecode = ShaderBytecode.Compile(
                Encoding.UTF8.GetBytes(PixelShaderSource),
                "main",
                "ps_4_0",
                ShaderFlags.None,
                EffectFlags.None,
                "MdbDiffuseMultiply.hlsl");
            var pixelShader = new ShaderDescription(
                "PSMdbDiffuseMultiply",
                ShaderStage.Pixel,
                new ShaderReflector(),
                pixelShaderBytecode);
            var meshTechnique = GetTechnique(DefaultRenderTechniqueNames.Mesh)
                ?? throw new InvalidOperationException("The default mesh render technique is unavailable.");

            meshTechnique.RemovePass(DefaultPassNames.Diffuse);
            meshTechnique.AddPass(new ShaderPassDescription(DefaultPassNames.Diffuse)
            {
                InputLayoutDescription = new InputLayoutDescription(
                    DefaultVSShaderByteCodes.VSMeshDefault,
                    DefaultInputLayout.VSInput),
                ShaderList =
                [
                    DefaultVSShaderDescriptions.VSMeshDefault,
                    pixelShader
                ],
                BlendStateDescription = DefaultBlendStateDescriptions.BSAlphaBlend,
                DepthStencilStateDescription = DefaultDepthStencilDescriptions.DSSDepthLessEqual
            });
        }

        private const string PixelShaderSource = """
            Texture2D texDiffuseMap : register(t0);
            SamplerState samplerSurface : register(s0);

            struct PSInput
            {
                float4 p : SV_POSITION;
                float4 vEye : POSITION0;
                float3 n : NORMAL;
                float4 wp : POSITION1;
                float4 sp : TEXCOORD1;
                float2 t : TEXCOORD0;
                float3 t1 : TANGENT;
                float3 t2 : BINORMAL;
                float4 c : COLOR;
                float4 c2 : COLOR1;
                float4 cDiffuse : COLOR2;
            };

            float4 main(PSInput input) : SV_Target
            {
                float4 baseColor = texDiffuseMap.Sample(samplerSurface, input.t) * input.c;
                float3 normal = normalize(input.n);
                float3 viewDirection = normalize(input.vEye.xyz);
                float lighting = clamp(0.5 + 0.5 * abs(dot(viewDirection, normal)), 0.0, 1.0);

                baseColor.rgb *= lighting;
                return baseColor;
            }
            """;
    }
}
