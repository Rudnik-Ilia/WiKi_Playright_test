namespace WikipediaTests.Utils;

public static class JsScripts
{
    public const string GetSectionText = @"
        var heading = document.getElementById('Debugging_features');
        if (!heading) return '';
        
        var text = ['Debugging features'];
        var container = heading.closest('.mw-heading') || heading.parentElement;
        var sibling = container.nextElementSibling;
        
        while (sibling && !sibling.classList?.contains('mw-heading') && sibling.tagName !== 'H3') {
            if (sibling.tagName === 'P' || sibling.tagName === 'UL') {
                text.push(sibling.textContent.trim().replace(/\[\d+\]/g, ''));
            }
            sibling = sibling.nextElementSibling;
        }
        return text.join(' ');
    ";
}
