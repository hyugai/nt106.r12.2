# Lab 4 Template Comparison

The project uses the .NET 10 WinForms layout from `template/`. The template menu contains a single **Bài 01** button that opens a blank `Bai01` form inside its content panel. [Template menu](../template/forms/menu.cs) · [Template form](../template/forms/template-bai01.Designer.cs)

## Bài 01 View HTML

The blank `Bai01` form gained a URL field, a **GET** button, a status label, and a read-only source area. Clicking **GET** validates the HTTP or HTTPS URL, fetches it asynchronously with `HttpClient`, and displays the decoded HTML in the embedded form. [Form layout](forms/lab04-bai01.Designer.cs) · [Request handler](forms/lab04-bai01.cs)

## Bài 02 Download HTML

The new `Bai02` form follows the template’s embedded-form pattern and adds a **Tải HTML…** button, a save dialog, and a field showing the saved path. It uses the same HTTP helper as Bài 01. After writing the response bytes to disk, it displays the saved path and the decoded HTML. [Form layout](forms/lab04-bai02.Designer.cs) · [Download handler](forms/lab04-bai02.cs)

## Bài 03 Browse the Web

The template menu gained a **Bài 03** button that opens `Bai03` as a separate window in the same application. The new form uses WebView2 to render pages and adds an address bar, back and forward navigation, and actions to save HTML or open its source in a second window. [Menu handler](forms/menu.cs) · [Browser form](forms/lab04-bai03.cs) · [Source viewer](forms/lab04-bai03-source.cs)
