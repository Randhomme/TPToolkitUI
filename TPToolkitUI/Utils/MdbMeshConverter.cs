using HelixToolkit;
using HelixToolkit.Maths;
using HelixToolkit.SharpDX;
using HelixToolkit.Wpf.SharpDX;
using System.IO;
using TPToolkitLib.Mesh.Classes;
using TPToolkitLib.Tools;
using TPToolkitLib.Utils;

namespace TPToolkitUI.Utils
{
    public static class MdbMeshConverter
    {
        private static readonly TextureModel WhiteTexture = new(
            [new Color4(1f, 1f, 1f, 1f)],
            1,
            1);

        public static IEnumerable<MeshGeometryModel3D> ConvertMdbMesh(MdbMesh mdbMesh)
        {
            IList<MeshGeometryModel3D> meshGeometryModel3Ds = [];

            if (mdbMesh.MeshModels.Count > 0)
            {
                var meshModel = mdbMesh.MeshModels[0];
                var groupedTriangles = meshModel.MdbTriangles.GroupBy((t) => t.TextureIndex);

                foreach (var materialGroup in groupedTriangles)
                {
                    if (materialGroup.Key < mdbMesh.Materials.Count)
                    {
                        var mdbMaterial = mdbMesh.Materials[materialGroup.Key];
                        var positions = new Vector3Collection();
                        var normals = new Vector3Collection();
                        var textureCoordinates = new Vector2Collection();
                        var colors = new Color4Collection();
                        var indices = new IntCollection();
                        var meshGeometry3D = new MeshGeometry3D()
                        {
                            Positions = positions,
                            Normals = normals,
                            TextureCoordinates = textureCoordinates,
                            Colors = colors,
                            TriangleIndices = indices,
                        };
                        var indiceDictionnary = new Dictionary<ushort, int>();
                        foreach (var triangle in materialGroup)
                        {
                            if (!indiceDictionnary.TryGetValue(triangle.P0, out var newIndice0))
                            {
                                newIndice0 = indiceDictionnary.Count;
                                indiceDictionnary[triangle.P0] = newIndice0;
                                var v0 = meshModel.MdbVertices[triangle.P0];
                                var vn0 = MdbTool.ToDirection(v0.NX, v0.NY);
                                positions.Add(new(v0.X, v0.Y, v0.Z));
                                normals.Add(new(vn0.X, -vn0.Z, vn0.Y));
                                textureCoordinates.Add(new(v0.U, v0.V));
                                colors.Add(new(v0.R / 255f, v0.G / 255f, v0.B / 255f, v0.A / 255f));
                            }
                            if (!indiceDictionnary.TryGetValue(triangle.P1, out var newIndice1))
                            {
                                newIndice1 = indiceDictionnary.Count;
                                indiceDictionnary[triangle.P1] = newIndice1;
                                var v1 = meshModel.MdbVertices[triangle.P1];
                                var vn1 = MdbTool.ToDirection(v1.NX, v1.NY);
                                positions.Add(new(v1.X, v1.Y, v1.Z));
                                normals.Add(new(vn1.X, -vn1.Z, vn1.Y));
                                textureCoordinates.Add(new(v1.U, v1.V));
                                colors.Add(new(v1.R / 255f, v1.G / 255f, v1.B / 255f, v1.A / 255f));
                            }
                            if (!indiceDictionnary.TryGetValue(triangle.P2, out var newIndice2))
                            {
                                newIndice2 = indiceDictionnary.Count;
                                indiceDictionnary[triangle.P2] = newIndice2;
                                var v2 = meshModel.MdbVertices[triangle.P2];
                                var vn2 = MdbTool.ToDirection(v2.NX, v2.NY);
                                positions.Add(new(v2.X, v2.Y, v2.Z));
                                normals.Add(new(vn2.X, -vn2.Z, vn2.Y));
                                textureCoordinates.Add(new(v2.U, v2.V));
                                colors.Add(new(v2.R / 255f, v2.G / 255f, v2.B / 255f, v2.A / 255f));
                            }

                            indices.Add(newIndice0);
                            indices.Add(newIndice1);
                            indices.Add(newIndice2);
                        }
                        meshGeometryModel3Ds.Add(new MeshGeometryModel3D()
                        {
                            Geometry = meshGeometry3D,
                            Material = GetDiffuseMaterialFromMdbMaterial(mdbMaterial),
                        });
                    }
                }
            }

            return meshGeometryModel3Ds;
        }

        private static DiffuseMaterial GetDiffuseMaterialFromMdbMaterial(MdbMaterial mdbMaterial)
        {
            TextureModel? diffuseMap = null;
            if (!string.IsNullOrWhiteSpace(mdbMaterial.TextureName)
                && !Path.GetFileNameWithoutExtension(mdbMaterial.TextureName).Equals("NULL", StringComparison.OrdinalIgnoreCase))
            {
                var texturePath = mdbMaterial.GetFullTexturePath();
                if (!File.Exists(texturePath))
                {
                    throw new FileNotFoundException(
                        $"Texture '{mdbMaterial.TextureName}' was not found at '{texturePath}'.",
                        texturePath);
                }
                var pngBytes = DDSUtils.ConvertDdsToPngBytes(texturePath);
                diffuseMap = new TextureModel(new MemoryStream(pngBytes), true);
            }

            return new DiffuseMaterial()
            {
                DiffuseColor = new(1f, 1f, 1f, 1f),
                DiffuseMap = diffuseMap ?? WhiteTexture,
            };
        }
    }
}
