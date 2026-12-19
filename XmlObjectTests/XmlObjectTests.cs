using Xunit;

namespace Greystate.Xml.Tests;

public class XmlObjectTests {

	[Fact]
	public void Can_Load_Xml_From_String() {
		var obj = new XmlObject("<root />");

		Assert.Equal("<root />", obj.Xml);
	}

	[Fact]
	public void Can_Load_Xml_From_File() {
		var obj = new XmlObject("Fixtures/data.xml");

		Assert.Equal($"""<?xml version="1.0" encoding="utf-8"?><data></data>""", obj.Xml);
	}

	[Fact]
	public void Normalizes_Xml() {
		var obj = new XmlObject("<rootWithNoSpaceBeforeSlash/>");

		Assert.Equal("<rootWithNoSpaceBeforeSlash />", obj.Xml);
	}

	[Fact]
	public void Has_No_Default_Xsl() {
		var obj = new XmlObject("<root/>");

		Assert.Equal("", obj.Xsl);
	}

	[Fact]
	public void Transforms_Immediately() {
		var obj = new XmlObject("Fixtures/data.xml", "Fixtures/transform.xslt");

		Assert.Equal("<root><!-- data element --></root>", obj.Output);
	}

	[Fact]
	public void Can_Do_QuickTransform_With_File() {
		var result = XmlObject.QuickTransform("Fixtures/data.xml", "Fixtures/transform.xslt");

		Assert.Equal("<root><!-- data element --></root>", result);
	}
}
