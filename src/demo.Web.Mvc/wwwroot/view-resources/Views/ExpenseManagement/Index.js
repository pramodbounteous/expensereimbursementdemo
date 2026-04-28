(function () {

    var _expenseService = abp.services.app.expense;

    var currentPage = 1;
    var pageSize = 5;
    var totalCount = 0;
    var pageData = [];

    function getStatusText(status) {
        if (status === 1) return "Pending";
        if (status === 2) return "Approved";
        if (status === 3) return "Rejected";
        return "";
    }

    function renderRows(data) {

        var rows = "";

        data.forEach(function (x) {

            var actions = `
                <button class="btn btn-sm btn-info btn-comment" data-id="${x.id}">
                    Comment
                </button>
            `;

            if (x.status === 1) {
                actions += `
                    <button class="btn btn-sm btn-success btn-approve" data-id="${x.id}">
                        Approve
                    </button>

                    <button class="btn btn-sm btn-danger btn-reject" data-id="${x.id}">
                        Reject
                    </button>
                `;
            }

            if (x.status === 3) {
                actions += `
                    <button class="btn btn-sm btn-dark btn-delete" data-id="${x.id}">
                        Delete
                    </button>
                `;
            }

            rows += `<tr>
                <td>${x.userName}</td>
                <td>${x.title}</td>
                <td>${x.expenseType}</td>
                <td>${x.amount}</td>
                <td>${x.expenseDate.substring(0, 10)}</td>
                <td>${getStatusText(x.status)}</td>
                <td>${x.managerComment ?? ''}</td>
                <td>${actions}</td>
            </tr>`;
        });

        $("#adminExpenseTable tbody").html(rows);

        var totalPages = Math.ceil(totalCount / pageSize);
        $("#pageInfo").text("Page " + currentPage + " of " + (totalPages || 1));
    }

    function loadData() {

        _expenseService.getAllExpensesPaged({
            skipCount: (currentPage - 1) * pageSize,
            maxResultCount: pageSize,
            search: $("#txtSearch").val(),
            expenseType: $("#filterType").val(),
            status: $("#filterStatus").val() || null
        }).done(function (result) {

            totalCount = result.totalCount;
            pageData = result.items;

            renderRows(pageData);
        });
    }

    $("#btnFilter").click(function () {
        currentPage = 1;
        loadData();
    });

    $("#btnPrev").click(function () {
        if (currentPage > 1) {
            currentPage--;
            loadData();
        }
    });

    $("#btnNext").click(function () {

        var totalPages = Math.ceil(totalCount / pageSize);

        if (currentPage < totalPages) {
            currentPage++;
            loadData();
        }
    });

    $(document).on("click", ".btn-approve", function () {

        var id = $(this).data("id");

        $("#approveId").val(id);
        $("#approveComment").val("");
        $("#approveAmount").val("");

        $("#approveModal").modal("show");
    });

    $(document).on("click", ".btn-reject", function () {

        var id = $(this).data("id");

        $("#rejectId").val(id);
        $("#rejectComment").val("");

        $("#rejectModal").modal("show");
    });

    $("#btnApproveSave").click(function () {

        _expenseService.approve({
            id: $("#approveId").val(),
            managerComment: $("#approveComment").val(),
            adjustedAmount: $("#approveAmount").val()
                ? parseFloat($("#approveAmount").val())
                : null
        }).done(function () {

            $("#approveModal").modal("hide");
            abp.notify.success("Expense approved successfully");
            loadData();
        });
    });

    $("#btnRejectSave").click(function () {

        _expenseService.reject({
            id: $("#rejectId").val(),
            managerComment: $("#rejectComment").val()
        }).done(function () {

            $("#rejectModal").modal("hide");
            abp.notify.success("Expense rejected successfully");
            loadData();
        });
    });

    $(document).on("click", ".btn-comment", function () {

        var id = $(this).data("id");

        var comment = prompt("Update comment");

        if (comment == null) return;

        _expenseService.updateManagerComment({
            id: id,
            managerComment: comment
        }).done(function () {

            abp.notify.success("Manager comment updated");
            loadData();
        });
    });

    $(document).on("click", ".btn-delete", function () {

        var id = $(this).data("id");

        _expenseService.delete(id).done(function () {

            abp.notify.success("Rejected expense deleted");
            loadData();
        });
    });

    loadData();

})();