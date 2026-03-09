/**
 * Bridge JS for WPF Masterclass
 * Handles communication between WebView2 and C# Host
 */

const WPF_Bridge = {
    copyCode: function(codeText) {
        if (window.chrome && window.chrome.webview) {
            window.chrome.webview.postMessage(JSON.stringify({
                type: 'COPY_CODE',
                data: codeText
            }));
        } else {
            console.warn("WPF Bridge not available. Simulation mode.");
            navigator.clipboard.writeText(codeText);
        }
    },

    reportProgress: function(status) {
        if (window.chrome && window.chrome.webview) {
            window.chrome.webview.postMessage(JSON.stringify({
                type: 'PROGRESS_UPDATE',
                data: status
            }));
        }
    }
};

// Global helper for copy buttons
function copyToClipboard(button, code) {
    WPF_Bridge.copyCode(code);
    
    // UI Feedback
    const originalText = button.innerHTML;
    button.innerHTML = "הועתק!";
    button.style.backgroundColor = "#10b981";
    setTimeout(() => {
        button.innerHTML = originalText;
        button.style.backgroundColor = "";
    }, 2000);
}
