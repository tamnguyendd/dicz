(function ($) {
    $.each(['show', 'hide'], function (i, ev) {
        var el = $.fn[ev];
        $.fn[ev] = function () {
            this.trigger(ev);
            return el.apply(this, arguments);
        };
    });

    ////https://www.buildinsider.net/web/jqueryref/062
    ////https://www.sitepoint.com/community/t/jquery-ajax-request-datafilter-problem/6627
    ////https://stackoverflow.com/questions/39217240/using-datafilter-from-jquery-ajax-with-json-data
    //$.ajaxSetup({

    //    dataFilter: function (rsData) {

    //        if (/^[\],:{}\s]*$/.test(rsData.replace(/\\["\\\/bfnrtu]/g, '@').
    //            replace(/"[^"\\\n\r]*"|true|false|null|-?\d+(?:\.\d*)?(?:[eE][+\-]?\d+)?/g, ']').
    //            replace(/(?:^|:|,)(?:\s*\[)+/g, ''))) {

    //            var TimeoutError = -2;
    //            var UnexpectedError = -1;

    //            var data = JSON.parse(rsData);
    //            console.log(data.code);
    //        }
    //        return rsData;
    //    }
    //});

    

})(jQuery);

// functions
function sendAjaxRequest(type, url, data, dataType = "json") {
    return $.ajax({
        type: type,
        url: url,
        data: data,
        dataType: dataType,
        contentType: false,
        processData: false
    });
}

function showWaiting() {
    $("#divWaiting").show();
}

function hideWaiting() {
    $("#divWaiting").hide();
}
