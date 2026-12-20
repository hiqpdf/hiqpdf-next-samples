# Select Media Type to Render a Different Layout for Screen or for Print

Using CSS media types, an HTML document can have one layout for screen and a different layout for print. The @media rule allows different styles for different media types within the same HTML document.

Source topic: https://www.hiqpdf.com/documentation/hiqpdf-next-dotnet/html/media-type-selection.htm

| File | Section | Lines |
| --- | --- | --- |
| `Sample1.html` | HTML Document with Different Styles for Screen and Print | 48 |

## Sample1.html - HTML Document with Different Styles for Screen and Print

```html
<html>
<head>
    <title>
        HTML to PDF Rendering Changes Based on Selected Media Type
    </title>
    <link href="styles/webfonts.css" type="text/css" rel="stylesheet">
    <style type="text/css">
        body {
            font-family: Verdana, sans-serif;
            font-size: 16px;
        }

        @media screen {
            p {
                font-family: Verdana, sans-serif;
                font-size: 14px;
                font-style: italic;
                color: Green;
            }
        }

        @media print {
            p {
                font-family: Verdana, sans-serif;
                font-size: 12px;
                color: Black;
            }
        }

        @media screen,print {
            p {
                font-weight: bold;
            }
        }
    </style>
</head>
<body>
    <br /><br />
    The style of the paragraph below is changed based on
    the selected media type:
    <br /><br />
    <p>
        This is a media type selection test. When viewing on screen
        the text is bigger, italic and green. When printing the
        text is smaller, normal and black.
    </p>
</body>
</html>
```
