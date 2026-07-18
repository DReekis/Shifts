using System;
using System.Collections.Generic;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media.Imaging;
using Microsoft.UI.Xaml.Printing;
using Windows.Data.Pdf;
using Windows.Graphics.Printing;
using Windows.Storage.Streams;
using WinRT.Interop;
using System.Runtime.InteropServices;

namespace Shift.App.Views;

public sealed partial class PrintPreviewDialog : ContentDialog
{
    private readonly byte[] _pdfBytes;
    private readonly IntPtr _hwnd;
    private PdfDocument? _pdfDocument;
    private PrintManager? _printManager;
    private PrintDocument? _printDocument;
    private IPrintDocumentSource? _printDocumentSource;
    private readonly List<UIElement> _printPages = new();
    private bool _isPrintManagerRegistered = false;

    [ComImport]
    [Guid("c5435a42-8d43-4e7b-a68a-bab311157cb7")]
    [InterfaceType(ComInterfaceType.InterfaceIsIInspectable)]
    public interface IPrintManagerInterop
    {
        IntPtr GetForWindow([In] IntPtr appWindow, [In] ref Guid riid);
        void ShowPrintUIForWindowAsync([In] IntPtr appWindow, [In] ref Guid riid, [Out] out IntPtr asyncOperation);
    }

    public PrintPreviewDialog(byte[] pdfBytes, IntPtr hwnd)
    {
        _pdfBytes = pdfBytes;
        _hwnd = hwnd;
        this.InitializeComponent();
        this.Loaded += PrintPreviewDialog_Loaded;
        this.Unloaded += PrintPreviewDialog_Unloaded;
    }

    private async void PrintPreviewDialog_Loaded(object sender, RoutedEventArgs e)
    {
        var stream = new InMemoryRandomAccessStream();
        using (var writer = new DataWriter(stream.GetOutputStreamAt(0)))
        {
            writer.WriteBytes(_pdfBytes);
            await writer.StoreAsync();
        }
        _pdfDocument = await PdfDocument.LoadFromStreamAsync(stream);
        
        if (_pdfDocument.PageCount > 0)
        {
            var page = _pdfDocument.GetPage(0);
            var imageStream = new InMemoryRandomAccessStream();
            await page.RenderToStreamAsync(imageStream);
            var bitmapImage = new BitmapImage();
            await bitmapImage.SetSourceAsync(imageStream);
            PreviewImage.Source = bitmapImage;
        }
    }

    private void PrintPreviewDialog_Unloaded(object sender, RoutedEventArgs e)
    {
        if (_isPrintManagerRegistered && _printManager != null)
        {
            _printManager.PrintTaskRequested -= PrintManager_PrintTaskRequested;
        }
    }

    private async void ContentDialog_PrimaryButtonClick(ContentDialog sender, ContentDialogButtonClickEventArgs args)
    {
        args.Cancel = true; 
        
        if (_pdfDocument == null) return;
        
        if (!_isPrintManagerRegistered)
        {
            // WinUI 3 PrintManager Interop
            var iid = new Guid("a5ce02df-cf8f-4aa9-9b08-cd904b52e4ce"); // IPrintManager
            var interop = (IPrintManagerInterop)Windows.Foundation.Metadata.ApiInformation.GetApiContractName("Windows.Foundation.UniversalApiContract");
            // Wait, this ComImport pattern fails if we can't instantiate it. 
            // In C# 10 / WinUI 3, we can just use WinRT.Interop.PrintManagerInterop directly!
            _printManager = PrintManagerInterop.GetForWindow(_hwnd);
            _printManager.PrintTaskRequested += PrintManager_PrintTaskRequested;
            _isPrintManagerRegistered = true;
        }
        
        _printDocument = new PrintDocument();
        _printDocumentSource = _printDocument.DocumentSource;
        _printDocument.Paginate += PrintDocument_Paginate;
        _printDocument.GetPreviewPage += PrintDocument_GetPreviewPage;
        _printDocument.AddPages += PrintDocument_AddPages;

        await PrintManagerInterop.ShowPrintUIForWindowAsync(_hwnd);
    }

    private void PrintManager_PrintTaskRequested(PrintManager sender, PrintTaskRequestedEventArgs args)
    {
        var deferral = args.Request.GetDeferral();
        var printTask = args.Request.CreatePrintTask("Shift Receipt", sourceRequested =>
        {
            sourceRequested.SetSource(_printDocumentSource);
        });
        
        printTask.Completed += (s, e) =>
        {
            DispatcherQueue.TryEnqueue(() => 
            {
                if (e.Completion == PrintTaskCompletion.Submitted)
                {
                    this.Hide();
                }
            });
        };
        deferral.Complete();
    }

    private void PrintDocument_Paginate(object sender, PaginateEventArgs e)
    {
        _printPages.Clear();
        var image = new Image { Source = PreviewImage.Source, Stretch = Microsoft.UI.Xaml.Media.Stretch.Uniform };
        _printPages.Add(image);
        _printDocument?.SetPreviewPageCount(_printPages.Count, PreviewPageCountType.Intermediate);
    }

    private void PrintDocument_GetPreviewPage(object sender, GetPreviewPageEventArgs e)
    {
        _printDocument?.SetPreviewPage(e.PageNumber, _printPages[e.PageNumber - 1]);
    }

    private void PrintDocument_AddPages(object sender, AddPagesEventArgs e)
    {
        foreach (var page in _printPages)
        {
            _printDocument?.AddPage(page);
        }
        _printDocument?.AddPagesComplete();
    }
}
