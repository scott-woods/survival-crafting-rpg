using Godot;

/// <param name="Impact">Multiplier for hit-stop and camera shake; heavier hits feel heavier.</param>
public readonly record struct HitData(int Damage, float Knockback, Vector2 SourcePosition, float Impact = 1f);
