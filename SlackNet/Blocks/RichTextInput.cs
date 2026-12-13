#nullable disable
namespace SlackNet.Blocks;

public class RichTextInput : TextInput
{
    public RichTextInput() : base("rich_text_input") { }

    /// <summary>
    /// The initial value in the rich text input when it is loaded.
    /// </summary>
    public RichTextBlock InitialValue { get; set; }

    /// <summary>
    /// The minimum number of visible text lines the input should display before scrolling. Controls the initial height of the input.
    /// </summary>
    public int? MinLines { get; set; }

    /// <summary>
    /// The maximum number of visible text lines the input can grow to before scrolling. Defaults to 8.
    /// </summary>
    public int? MaxLines { get; set; }
}

[SlackType("rich_text_input")]
public class RichTextInputAction : BlockAction
{
    public RichTextBlock RichTextValue { get; set; }
}

[SlackType("rich_text_input")]
public class RichTextInputValue : ElementValue
{
    public RichTextBlock RichTextValue { get; set; }
}