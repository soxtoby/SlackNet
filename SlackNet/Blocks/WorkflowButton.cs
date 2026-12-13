#nullable disable
using System.Collections.Generic;

namespace SlackNet.Blocks;

/// <summary>
/// Allows users to run a link trigger with customizable inputs.
/// </summary>
/// <remarks>See the <a href="https://docs.slack.dev/reference/block-kit/block-elements/workflow-button-element">Slack documentation</a> for more information.</remarks>
[SlackType("workflow_button")]
public class WorkflowButton() : BlockElement("workflow_button"), IActionElement
{
    /// <summary>
    /// A text object that defines the button's text.
    /// </summary>
    public PlainText Text { get; set; }

    /// <summary>
    /// Details about the workflow that will run when the button is clicked.
    /// </summary>
    public ButtonWorkflow Workflow { get; set; }

    /// <summary>
    /// An identifier for the action. Use this when you receive an interaction payload to identify the source of the action.
    /// Every <see cref="ActionId"/> in a block should be unique.
    /// </summary>
    public string ActionId { get; set; }

    /// <summary>
    /// Decorates buttons with alternative visual color schemes. Use this option with restraint.
    /// </summary>
    [IgnoreIfDefault]
    public ButtonStyle Style { get; set; }

    /// <summary>
    /// A label for longer descriptive text about a button element. This label will be read out by screen readers instead of the button <see cref="Text"/> object.
    /// </summary>
    public string AccessibilityLabel { get; set; }
}

/// <summary>
/// Defines an object containing workflow information.
/// </summary>
/// <remarks>See the <a href="https://docs.slack.dev/reference/block-kit/composition-objects/workflow-object">Slack documentation</a> for more information.</remarks>
public class ButtonWorkflow
{
    /// <summary>
    /// Information about the workflow's trigger.
    /// </summary>
    public WorkflowLinkTrigger Trigger { get; set; }
}

/// <summary>
/// Defines an object containing trigger information.
/// </summary>
/// <remarks>See the <a href="https://docs.slack.dev/reference/block-kit/composition-objects/trigger-object">Slack documentation</a> for more information.</remarks>
public class WorkflowLinkTrigger
{
    /// <summary>
    /// A link trigger URL. Must be associated with a valid trigger.
    /// </summary>
    public string Url { get; set; }

    /// <summary>
    /// Input parameters for the workflow.
    /// Each name must match an input parameter defined on the workflow of the trigger, and the input parameter mapping on the trigger must be customizable.
    /// Each value must match the type defined by the workflow input parameter of the matching name.
    /// These values may be visible client-side to end users, so you should not share sensitive information or secrets in them.
    /// </summary>
    [IgnoreIfEmpty]
    public IList<TriggerInputParameter> CustomizableInputParameters { get; set; } = [];
}

public class TriggerInputParameter
{
    public string Name { get; set; }
    public object Value { get; set; }
}
