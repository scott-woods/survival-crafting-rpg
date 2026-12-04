using Godot;

public partial class IngredientRow : HBoxContainer
{
    public void Setup(Ingredient ingredient, int have, int need)
    {
        GetNode<TextureRect>("%Icon").Texture = ingredient.Item?.Icon;
        GetNode<Label>("%Name").Text = ingredient.Item != null
            ? ingredient.Item.DisplayName
            : $"Any {ingredient.Tag}";

        var count = GetNode<Label>("%Count");
        count.Text = $"{have}/{need}";
        count.Modulate = have >= need ? Colors.White : new Color(1f, 0.45f, 0.45f);
    }
}