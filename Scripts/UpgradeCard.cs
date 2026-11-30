using Godot;
using System;

public class UpgradeCard : Button
{
    public Modifier modifier;
    public Unit target;
    public TextureRect image;
    public RichTextLabel title;
    public RichTextLabel description;


    public UpgradeCard()
    {
        
    }

    public override void _Ready()
    {
        image = GetNode<TextureRect>("Image");
        title = GetNode<RichTextLabel>("Title");
        description = GetNode<RichTextLabel>("Description");
    }


    public void setModifier()
    {
        //set modifier and target before calling this
        string targetName = target is Rouge ? "Rogue" : target.GetType().Name;
        title.Text = modifier.name + " - " + targetName;
        description.Text = modifier.description;

        image.Texture = GD.Load<Texture>(modifier.iconPath);
        image.Expand = true;
        image.StretchMode = TextureRect.StretchModeEnum.KeepAspectCentered;

        //lets clicks reach the button
        image.MouseFilter = MouseFilterEnum.Ignore;
        title.MouseFilter = MouseFilterEnum.Ignore;
        description.MouseFilter = MouseFilterEnum.Ignore;
    }

    public void getModifier()
    {
        
    }

}
