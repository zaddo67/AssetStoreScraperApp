using AngleSharp.Dom;
using AngleSharp.Html.Parser;
using System;
using System.Collections.Generic;
using System.Linq;

namespace AssetStoreScraperApp.Models
{
    public class HtmlSanitizer
    {
        private const string VoidElements = "area,br,col,hr,img,wbr";
        private const string OptionalEndTagBlockElements = "colgroup,dd,dt,li,p,tbody,td,tfoot,th,thead,tr";
        private const string OptionalEndTagInlineElements = "rp,rt";
        private const string OptionalEndTagElements = OptionalEndTagInlineElements + "," + OptionalEndTagBlockElements;
        private const string BlockElements = OptionalEndTagBlockElements + ",address,article,aside,blockquote,caption,center,del,dir,div,dl,figure,figcaption,footer,h1,h2,h3,h4,h5,h6,header,hgroup,hr,ins,map,menu,nav,ol,pre,section,table,ul";
        private const string InlineElements = OptionalEndTagInlineElements + ",a,abbr,acronym,b,bdi,bdo,big,br,cite,code,del,dfn,em,font,i,img,ins,kbd,label,map,mark,q,ruby,rp,rt,s,samp,small,span,strike,sub,sup,time,tt,u,var";
        private const string DefaulValidElements = VoidElements + "," + BlockElements + "," + InlineElements + "," + OptionalEndTagElements;
        private const string DefaulUriAttrs = "background,cite,href,longdesc,src,xlink:href";
        private const string DefaulSrcsetAttrs = "srcset";
        private const string DefaultHtmlAttrs = "abbr,align,alt,axis,bgcolor,border,cellpadding,cellspacing,class,clear,color,cols,colspan,compact,coords,dir,face,headers,height,hreflang,hspace,ismap,lang,language,nohref,nowrap,rel,rev,rows,rowspan,rules,scope,scrolling,shape,size,span,start,summary,tabindex,target,title,type,valign,value,vspace,width";
        private const string DefaulValidAttrs = DefaulUriAttrs + "," + DefaulSrcsetAttrs + "," + DefaultHtmlAttrs;

        public ISet<string> ValidElements { get; } = SplitToHashSet(DefaulValidElements);
        public ISet<string> ValidAttributes { get; } = SplitToHashSet(DefaulValidAttrs);

        public string SanitizeHtmlFragment(string html)
        {
            var element = ParseHtmlFragment(html);
            for (var i = element.ChildNodes.Length - 1; i >= 0; i--)
            {
                Sanitize(element.ChildNodes[i]);
            }

            var result = element.InnerHtml.Trim();

            if (result.StartsWith(":")) result = result.Substring(1).Trim();

            return result;
        }

        private static IElement ParseHtmlFragment(string content)
        {
            var uniqueId = Guid.NewGuid().ToString("N");

            var parser = new HtmlParser();
            var document = parser.ParseDocument($"<div id='{uniqueId}'>{content}</div>");
            var element = document.GetElementById(uniqueId);
            return element;
        }

        private void Sanitize(INode node)
        {
            if (node is IElement htmlElement)
            {
                if (!IsValidElement(htmlElement.TagName))
                {
                    htmlElement.Remove();
                    return;
                }

                for (var i = htmlElement.Attributes.Length - 1; i >= 0; i--)
                {
                    var attribute = htmlElement.Attributes[i];
                    if (!IsValidAttribute(attribute.Name))
                    {
                        htmlElement.RemoveAttribute(attribute.NamespaceUri, attribute.Name);
                    }
                }
            }

            if (node is IComment commentElement)
            {
                commentElement.Remove();
                return;
            }

            for (var i = node.ChildNodes.Length - 1; i >= 0; i--)
            {
                Sanitize(node.ChildNodes[i]);
            }
        }

        private bool IsValidElement(string tagName)
        {
            return ValidElements.Contains(tagName);
        }

        private bool IsValidAttribute(string attributeName)
        {
            return ValidAttributes.Contains(attributeName);
        }

        private static HashSet<string> SplitToHashSet(string text)
        {
            return text.Split(',').ToHashSet(System.StringComparer.OrdinalIgnoreCase);
        }
    }
}
