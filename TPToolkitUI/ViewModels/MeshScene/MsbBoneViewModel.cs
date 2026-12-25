using HelixToolkit.SharpDX.Animations;
using SharpGLTF.Schema2;
using TPToolkitLib.MeshScene.Classes;
using TPToolkitUI.CustomAttributes;
using TPToolkitUI.Services;
using TPToolkitUI.Utils;

namespace TPToolkitUI.ViewModels.MeshScene
{
    public class MsbBoneViewModel : MsbElementViewModel<MsbBone>, ICopyable<MsbBoneViewModel>
    {
        private readonly IEnumerable<MsbNodeViewModel> nodes;
        private readonly IEnumerable<MsbMeshViewModel> meshes;
        private readonly IEnumerable<MsbBoneViewModel> bones;
        private readonly IEnumerable<MsbAnimationViewModel> animations;

        public string InfluenceMapName
        {
            get => Model.InfluenceMapName;
            set => SetAndValidateProperty(Model.InfluenceMapName, value, Model, (m, s) => m.InfluenceMapName = s);
        }

        [Float]
        public string RestLength
        {
            get => Model.RestLength.ToString("F6");
            set => SetAndValidateProperty(Model.RestLength.ToString(), value, Model, (m, s) => m.RestLength = float.Parse(s));
        }

        public MsbBoneViewModel(ICopyPasteService copyPasteService, MsbBone model, IEnumerable<MsbNodeViewModel> nodes, IEnumerable<MsbMeshViewModel> meshes, IEnumerable<MsbBoneViewModel> bones, IEnumerable<MsbAnimationViewModel> animations, CompositeObservableCollection<MsbElementViewModel> parentCollection) : base(copyPasteService, model, nodes, meshes, bones, animations, parentCollection)
        {
            this.nodes = nodes;
            this.meshes = meshes;
            this.bones = bones;
            this.animations = animations;
        }

        public MsbBoneViewModel Copy()
        {
            var model = new MsbBone(Name)
            {
                Pivot = Model.Pivot,
                Position = Model.Position,
                Rotation = Model.Rotation,
                Parent = Model.Parent,
                InfluenceMapName = Model.InfluenceMapName,
                RestLength = Model.RestLength
            };
            foreach (var attribute in Model.MsbAttributes)
                model.MsbAttributes.Add(new MsbAttribute { AttributeName = attribute.AttributeName, DescriptorName = attribute.DescriptorName });

            var copy = new MsbBoneViewModel(copyPasteService, model, nodes, meshes, bones, animations, ParentCollection)
            {
                ParentElement = this.ParentElement,
                HasParentElement = this.HasParentElement
            };
            return copy;
        }
    }
}
