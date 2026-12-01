using Kindred.Data;
using UnityEngine;
using UnityEngine.UIElements;

namespace Kindred.Features.Collection
{
    /// <summary>
    /// Collection screen built with UI Toolkit: a grid of creatures (locked ones greyed out)
    /// and a detail panel with level and stats for the tapped owned creature.
    /// </summary>
    [RequireComponent(typeof(UIDocument))]
    public sealed class CollectionScreen : MonoBehaviour
    {
        private Label detail;

        /// <summary>Called by the composition root once the model is ready.</summary>
        public void Show(CollectionModel model)
        {
            var root = GetComponent<UIDocument>().rootVisualElement;
            root.Clear();
            root.style.paddingTop = root.style.paddingLeft = root.style.paddingRight = 24;

            detail = new Label("Tap a creature") { name = "detail" };
            detail.style.fontSize = 28;
            detail.style.marginBottom = 16;
            root.Add(detail);

            var grid = new VisualElement { name = "grid" };
            grid.style.flexDirection = FlexDirection.Row;
            grid.style.flexWrap = Wrap.Wrap;
            foreach (var entry in model.Entries) grid.Add(CreateCard(entry));
            root.Add(grid);
        }

        private VisualElement CreateCard(CollectionEntry entry)
        {
            var card = new Button { name = $"card-{entry.Definition.Id}" };
            card.style.width = 200;
            card.style.height = 120;
            card.style.fontSize = 22;
            card.SetEnabled(entry.IsOwned);
            card.text = entry.IsOwned
                ? $"{entry.Definition.DisplayName}\n{entry.Definition.Element} · {entry.Definition.Rarity}"
                : "???\nLocked";
            card.clicked += () => ShowDetail(entry);
            return card;
        }

        private void ShowDetail(CollectionEntry entry)
        {
            var stats = entry.Stats;
            detail.text = $"{entry.Definition.DisplayName}  Lv {entry.Level}  " +
                          $"HP {stats.Hp}  ATK {stats.Attack}  SPD {stats.Speed}";
        }
    }
}
