using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using EasyAssertions;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using NUnit.Framework;
using SlackNet.Blocks;
using SlackNet.Events;
using SlackNet.Interaction;
using SlackNet.WebApi;

namespace SlackNet.Tests;

public class SerializationTests
{
    private JsonSerializerSettings _sut;

    [SetUp]
    public void SetUp()
    {
        _sut = Default.JsonSettings().SerializerSettings;
    }

    [Test]
    public void SnakeCaseJson_DeserializedToPascalCase()
    {
        var result = Deserialize<SimpleType>(@"{ ""some_property"": ""foo"" }");
        result.SomeProperty.ShouldBe("foo");
    }

    [Test]
    public void PascalCaseProperties_SerializedAsSnakeCase()
    {
        var result = Serialize(new SimpleType { SomeProperty = "foo" });
        result.ShouldBe(@"{""some_property"":""foo""}");
    }

    [Test]
    public void EnumValues_DeserializedFromSnakeCase()
    {
        var result = Deserialize<EnumProperty>(@"{ ""property"": ""test_value"" }");
        result.Property.ShouldBe(TestEnum.TestValue);
    }

    [Test]
    public void EnumValues_SerializedToSnakeCase()
    {
        var result = Serialize(new EnumProperty { Property = TestEnum.TestValue });
        result.ShouldBe(@"{""property"":""test_value""}");
    }

    [Test]
    public void EnumValues_WithEnumMemberAttribute_DeserializedFromAttributeValue()
    {
        var result = Deserialize<EnumProperty>(@"{ ""property"": ""other_value"" }");
        result.Property.ShouldBe(TestEnum.RenamedValue);
    }

    [Test]
    public void EnumValues_WithEnumMemberAttribute_SerializedToAttributeValue()
    {
        var result = Serialize(new EnumProperty { Property = TestEnum.RenamedValue });
        result.ShouldBe(@"{""property"":""other_value""}");
    }

    [Test]
    public void SlackTypesCanBeDeserialized()
    {
        var result = Deserialize<Event>(@"{ ""type"": ""message"", ""text"": ""foo"" }");
        result.ShouldBeA<MessageEvent>()
            .And.Text.ShouldBe("foo");
    }

    [Test]
    public void SlackSubTypesCanBeDeserialized()
    {
        var result = Deserialize<Event>(@"{ ""type"": ""message"", ""subtype"": ""bot_message"", ""text"": ""foo"" }");
        result.ShouldBeA<BotMessage>()
            .And.Text.ShouldBe("foo");
    }

    [Test]
    public void SlackSubTypesWithSpecifiedTypePropertyCanBeDeserialized()
    {
        var result = Deserialize<StringArray>(@"{ ""type"": ""array"", ""item_type"": ""string"", ""value"": [ { ""type"": ""string"", ""value"": ""foo"" } ] }");
        result.ShouldBeA<StringArray>()
            .And.Value.ShouldMatch(["foo"], (a, e) => a.Value.ShouldBe(e));
    }

    [Test]
    public void SlackType_SharedByEventAndMessageSubtype_DeserializedAsEvent()
    {
        var result = Deserialize<Event>(@"{ ""type"": ""channel_archive"", ""channel"": ""C1"" }");
        result.ShouldBeA<ChannelArchive>()
            .And.Channel.ShouldBe("C1");
    }

    [Test]
    public void SlackSubType_SharedByEventAndMessageSubtype_DeserializedAsMessageSubtype()
    {
        var result = Deserialize<Event>(@"{ ""type"": ""message"", ""subtype"": ""channel_archive"", ""channel"": ""C1"" }");
        result.ShouldBeA<ChannelArchiveMessage>()
            .And.Channel.ShouldBe("C1");
    }

    [Test]
    public void SlackType_SharedWithBaseType_DeserializedAsDerivedType()
    {
        var result = Deserialize<InteractionRequest>(@"{ ""type"": ""message_action"" }");
        result.ShouldBeA<MessageShortcut>();
    }

    [Test]
    public void SlackType_SharedByTypesWithDifferentBaseTypes_DeserializedAsTypeForContainer()
    {
        var result = Deserialize<RichTextBlock>(@"{
            ""type"": ""rich_text"",
            ""elements"": [
                { ""type"": ""list_record"", ""file_id"": ""F1"" },
                { ""type"": ""rich_text_section"", ""elements"": [{ ""type"": ""list_record"", ""file_id"": ""F2"" }] }
            ]
        }");

        result.Elements[0].ShouldBeA<RichTextListRecord>()
            .And.FileId.ShouldBe("F1");
        result.Elements[1].ShouldBeA<RichTextSection>()
            .And.Elements.ShouldBeASingular<RichTextListRecordLink>()
            .And.FileId.ShouldBe("F2");
    }

    [Test]
    public void SlackSubTypesWithSpecifiedTypePropertyAndNoType_CanBeDeserialized()
    {
        var result = Deserialize<RichTextSectionElement>(@"{ ""type"": ""citation"", ""details"": { ""citation_type"": ""web"", ""title"": ""foo"" } }");
        result.ShouldBeA<RichTextCitation>()
            .And.Details.ShouldBeA<WebCitationDetails>()
            .And.Title.ShouldBe("foo");
    }

    [Test]
    public void SlackTypePropertyCanBeDeserialized()
    {
        var result = Deserialize<HasSlackTypeProperty>(@"{ ""event"": { ""type"": ""message"", ""text"": ""foo"" } }");
        result.Event.ShouldBeA<MessageEvent>()
            .And.Text.ShouldBe("foo");
    }

    [Test]
    public void SlackTypesInArrayCanBeDeserialized()
    {
        var result = Deserialize<HasSlackTypeArray>(@"{ ""event_list"": [{ ""type"": ""message"", ""text"": ""foo"" }] }");
        result.EventList.ShouldBeASingular<MessageEvent>()
            .And.Text.ShouldBe("foo");
    }

    [Test]
    public void Icons()
    {
        var result = Deserialize<Icons>(@"{ ""icon_32"": ""foo"", ""icon_64"": ""bar"" }");
        result.Images["icon_32"].ShouldBe("foo");
        result.Images["icon_64"].ShouldBe("bar");
    }

    [Test]
    public void IgnoreIfEmpty_IsEmpty_Ignored()
    {
        var result = Serialize(new IgnoreIfEmptyProperty { List = [] });
        result.ShouldBe("{}");
    }

    [Test]
    public void IgnoreIfEmpty_NotEmpty_Serialized()
    {
        var result = Serialize(new IgnoreIfEmptyProperty { List = ["foo"] });
        result.ShouldBe(@"{""list"":[""foo""]}");
    }

    [Test]
    public void IgnoreIfDefault_IsDefault_Ignored()
    {
        var result = Serialize(new IgnoreIfDefaultProperty { EnumValue = TestEnum.Default, BoolValue = false });
        result.ShouldBe("{}");
    }

    [Test]
    public void IgnoreIfDefault_NotDefault_Serialized()
    {
        var result = Serialize(new IgnoreIfDefaultProperty { EnumValue = TestEnum.TestValue, BoolValue = true });
        result.ShouldBe(@"{""enum_value"":""test_value"",""bool_value"":true}");
    }

    [Test]
    public void UserProfileFields_EmptyArray_IsEmpty()
    {
        var result = Deserialize<UserProfile>(@"{""fields"":[],""phone"":""123""}");
        result.Fields.ShouldBeEmpty();
        result.Phone.ShouldBe("123");
    }

    [Test]
    public void UserProfileFields_PopulatedObject_IsPopulated()
    {
        var result = Deserialize<UserProfile>(@"{""fields"":{""fieldId"":{""value"":""foo""}},""phone"":""123""}");
        result.Fields.Keys.ShouldMatch(new[] { "fieldId" });
        result.Fields["fieldId"].Value.ShouldBe("foo");
        result.Phone.ShouldBe("123");
    }

    [Test]
    public void DateTime_SerializedAsDateString()
    {
        Serialize(new HasDateTimeProperty { Required = new DateTime(2001, 2, 3) })
            .ShouldBe(@"{""required"":""2001-02-03""}");

        Serialize(new HasDateTimeProperty { Required = new DateTime(2001, 2, 3), Optional = new DateTime(2004, 5, 6) })
            .ShouldBe(@"{""required"":""2001-02-03"",""optional"":""2004-05-06""}");
    }

    [Test]
    public void DateTime_DeserializedFromDateString()
    {
        Deserialize<HasDateTimeProperty>(@"{""required"":""2001-02-03""}")
            .Assert(o =>
                {
                    o.Required.ShouldBe(new DateTime(2001, 2, 3));
                    o.Optional.ShouldBeNull();
                });

        Deserialize<HasDateTimeProperty>(@"{""required"":""2001-02-03"",""optional"":""2004-05-06""}")
            .Assert(o =>
                {
                    o.Required.ShouldBe(new DateTime(2001, 2, 3));
                    o.Optional.ShouldBe(new DateTime(2004, 5, 6));
                });
    }

    [Test]
    public void TimeSpan_SerializedAsHoursAndMinutes()
    {
        Serialize(new HasTimeSpanProperty { Required = new TimeSpan(1, 2, 3) })
            .ShouldBe(@"{""required"":""01:02""}");

        Serialize(new HasTimeSpanProperty { Required = new TimeSpan(13, 14, 15), Optional = new TimeSpan(16, 17, 18) })
            .ShouldBe(@"{""required"":""13:14"",""optional"":""16:17""}");
    }

    [Test]
    public void TimeSpan_DeserializedFromHoursAndMinutes()
    {
        Deserialize<HasTimeSpanProperty>(@"{""required"":""01:02""}")
            .Assert(o =>
                {
                    o.Required.ShouldBe(new TimeSpan(1, 2, 0));
                    o.Optional.ShouldBeNull();
                });

        Deserialize<HasTimeSpanProperty>(@"{""required"":""13:14"",""optional"":""16:17""}")
            .Assert(o =>
                {
                    o.Required.ShouldBe(new TimeSpan(13, 14, 0));
                    o.Optional.ShouldBe(new TimeSpan(16, 17, 0));
                });
    }

    [TestCase("2001-02-03")]
    [TestCase("2001-02-03T04:05:06")]
    [TestCase("2001-02-03T04:05:06Z")]
    [TestCase("2001-02-03T04:05:06+07:00")]
    public void DateString_DeserializedToStringProperty_Unchanged(string date)
    {
        var result = Deserialize<Event>($@"{{ ""type"": ""message"", ""text"": ""{date}"" }}");
        result.ShouldBeA<MessageEvent>()
            .And.Text.ShouldBe(date);
    }

    [TestCase("2001-02-03")]
    [TestCase("2001-02-03T04:05:06+07:00")]
    public void DateString_InWebApiResponse_Unchanged(string date)
    {
        var response = Deserialize<WebApiResponse>($@"{{ ""ok"": true, ""messages"": [{{ ""type"": ""message"", ""text"": ""{date}"" }}] }}");

        var result = response.Data.ToObject<ConversationHistoryResponse>(JsonSerializer.Create(_sut));

        result.Messages.ShouldBeASingular<MessageEvent>()
            .And.Text.ShouldBe(date);
    }

    [Test]
    public void JsonData_ToObject_UsesSettingsItWasReadWith()
    {
        var result = JsonConvert.DeserializeObject<HasJsonDataProperty>(@"{ ""Data"": { ""SomeProperty"": ""foo"" } }", new JsonSerializerSettings());

        result.Data.ToObject<SimpleType>().SomeProperty.ShouldBe("foo");
    }

    [Test]
    public void JsonData_Null_DeserializedAsNull()
    {
        Deserialize<HasJsonDataProperty>(@"{ ""data"": null }").Data.ShouldBeNull();
    }

    [Test]
    public void ExtraProperty_ReadWithSlackConventions()
    {
        var result = Deserialize<Event>(@"{ ""type"": ""unknown_event"", ""extra_text"": ""foo"", ""extra_object"": { ""some_property"": ""bar"" } }");

        result.ExtraProperty<string>("extra_text").ShouldBe("foo");
        result.ExtraProperty<SimpleType>("extra_object").SomeProperty.ShouldBe("bar");
    }

    [Test]
    public void ExtraProperty_ReadWithSettingsItWasReadWith()
    {
        var jsonSettings = new SlackJsonSettings(new JsonSerializerSettings());
        var result = JsonConvert.DeserializeObject<Event>(@"{ ""extra_object"": { ""SomeProperty"": ""foo"" } }", jsonSettings.SerializerSettings);

        result.ExtraProperty<SimpleType>("extra_object").SomeProperty.ShouldBe("foo");
    }

    [Test]
    public void SetExtraProperty_SerializedWithSlackConventions()
    {
        var slackEvent = new Event();
        slackEvent.SetExtraProperty("extra_object", new SimpleType { SomeProperty = "foo" });

        Serialize(slackEvent).ShouldBe(@"{""extra_object"":{""some_property"":""foo""}}");
    }

    [Test]
    public void ObsoleteJTokenProperty_ReadsJsonDataProperty()
    {
#pragma warning disable CS0618 // Exercises the obsolete JObject property.
        Deserialize<FunctionData>(@"{ ""inputs"": { ""user_id"": ""U123"" } }").Inputs.Value<string>("user_id").ShouldBe("U123");
#pragma warning restore CS0618
    }

    private string Serialize(object obj) => JsonConvert.SerializeObject(obj, _sut);

    private T Deserialize<T>(string json) => JsonConvert.DeserializeObject<T>(json, _sut);

    class SimpleType
    {
        public string SomeProperty { get; set; }
    }

    class EnumProperty
    {
        public TestEnum Property { get; set; }
    }

    enum TestEnum
    {
        Default,
        TestValue,
        [EnumMember(Value = "other_value")] RenamedValue
    }

    class HasSlackTypeProperty
    {
        public Event Event { get; set; }
        public IList<Event> EventList { get; set; }
    }

    class HasSlackTypeArray
    {
        public Event Event { get; set; }
        public IList<Event> EventList { get; set; }
    }

    class IgnoreIfEmptyProperty
    {
        [IgnoreIfEmpty] public IList<string> List { get; set; }
    }

    class IgnoreIfDefaultProperty
    {
        [IgnoreIfDefault] public TestEnum EnumValue { get; set; }
        [IgnoreIfDefault] public bool BoolValue { get; set; }
    }

    class HasDateTimeProperty
    {
        public DateTime Required { get; set; }
        public DateTime? Optional { get; set; }
    }

    class HasJsonDataProperty
    {
        public JsonData Data { get; set; }
    }

    class HasTimeSpanProperty
    {
        public TimeSpan Required { get; set; }
        public TimeSpan? Optional { get; set; }
    }
}
