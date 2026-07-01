$(function () {
    $(".datatable").DataTable({ pageLength: 10, responsive: true });

    $("#sidebarToggle").on("click", function () {
        if (window.innerWidth < 820) {
            document.body.classList.toggle("sidebar-open");
        } else {
            document.body.classList.toggle("sidebar-collapsed");
        }
    });

    $(".add-line").on("click", function () {
        const target = $($(this).data("target"));
        const index = target.children(".dynamic-row").length;
        const template = target.children(".dynamic-row").first().clone();
        template.find("select,input").each(function () {
            const name = $(this).attr("name").replace(/\[\d+\]/, `[${index}]`);
            $(this).attr("name", name).val("");
        });
        target.append(template);
    });

    $(document).on("click", ".remove-line", function () {
        const rows = $(this).closest(".line-list").children(".dynamic-row");
        if (rows.length > 1) $(this).closest(".dynamic-row").remove();
    });
});
