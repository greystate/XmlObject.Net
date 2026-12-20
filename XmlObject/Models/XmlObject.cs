namespace Greystate.Xml;

using System.Xml;
using System.Xml.Xsl;
using System.Xml.XPath;

public enum Status {
	Empty,
	Loading,
	Ready,
	Error
}

[Flags]
public enum ProcessFlag {
	UseXslTemplate = 0b_0000_0001,
	NoTransform    = 0b_0000_0010,
	NoErrors       = 0b_0000_0100,
	NoCacheXml     = 0b_0000_1000,
	NoCacheXsl     = 0b_0001_0000,
}

public class XmlObject {

	/// <summary>
	/// Gets a value indicationg whether an error has occurred.
	/// </summary>
	public bool Error { get; internal set; } = false;

	/// <summary>
	/// Gets the description of an error if one has occurred.
	/// </summary>
	public string? ErrorDesc { get; internal set; }

	/// <summary>
	/// Gets or sets the input XML document.
	/// </summary>
	public XmlDocument? Input { get; set; }

	/// <summary>
	/// Gets the output of transforming the <c>Input</c> document with the <c>Stylesheet</c> document.
	/// </summary>
	public string? Output { get; internal set; }
	public XslCompiledTransform? Processor { get; internal set; }
	public XmlDocument? Stylesheet { get; set; }

	/// <summary>
	/// Gets or sets a value indicating whether to validate the XML documents when parsed.
	/// </summary>
	public bool ValidateOnParse { get; set; } = true;

	/// <summary>
	/// Creates the object and loads the specified XML from file or XML string.
	/// </summary>
	/// <param name="xmlFileSpec">The XML as either a file path or as a string of XML.</param>
	/// <param name="xslFileSpec">Optional XSLT to load, either as a file path or as a string of XML.</param>
	/// <remarks>If the XSLT is specified, the object will transform the XML automatically.</remarks>
	public XmlObject(string xmlFileSpec, string? xslFileSpec = null) {
		if (xmlFileSpec is null) { return; }

		Input = new XmlDocument();
		Stylesheet = new XmlDocument();

		if (xmlFileSpec.Contains("<")) {
			Input?.LoadXml(xmlFileSpec);
		} else {
			Input?.Load(MapPath(xmlFileSpec));
		}

		if (xslFileSpec is not null) {
			if (xslFileSpec.Contains("<")) {
				Stylesheet?.LoadXml(xslFileSpec);
			} else {
				Stylesheet?.Load(MapPath(xslFileSpec));
			}

			Transform();
		}
	}

	public string Status {
		get => string.Empty;
	}

	public string Xml {
		get => Input?.OuterXml ?? string.Empty;
	}

	public string Xsl {
		get => Stylesheet?.OuterXml ?? string.Empty;
	}

	public void AddObject() {}

	/// <summary>
	/// Transforms the XML using the XSLT stylesheet.
	/// </summary>
	/// <returns>The transformed result.</returns>
	public string Transform() {
		string result = string.Empty;
		Processor = new XslCompiledTransform();

		if (Stylesheet is not null && Input is not null) {
			Processor.Load(Stylesheet);

			using (StringWriter output = new StringWriter())
			using (XmlWriter xw = XmlWriter.Create(output, Processor.OutputSettings)) {
				Processor.Transform(Input.BaseURI, xw);
				result = output.ToString();
			}
		}

		// Set Output property to result
		Output = result;

		return result;
	}

	/// <summary>
	/// Load an XML file and transform it with an XSLT stylesheet right away,
	/// returning the transformed result.
	/// </summary>
	/// <param name="xmlFileSpec">The XML as either a file path or as a string of XML.</param>
	/// <param name="xslFileSpec">Optional XSLT to load, either as a file path or as a string of XML.</param>
	/// <returns>The transformed result.</returns>
	public static string? QuickTransform(string xmlFileSpec, string xslFileSpec) {
		var obj = new XmlObject(xmlFileSpec, xslFileSpec);

		return obj.Output;
	}

	#region private interface

	private string MapPath(string filePath) {
		var currentDir = Environment.CurrentDirectory;
		return Path.Combine(currentDir, filePath);
	}

	#endregion
}
