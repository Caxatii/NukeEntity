using _Project.Views.UI;

namespace _Project.Ecs.Components.Mono
{
    public struct TextViewComponent : IMonoComponent<TextView>
    {
        public TextView Component { get; set; }
    }
}