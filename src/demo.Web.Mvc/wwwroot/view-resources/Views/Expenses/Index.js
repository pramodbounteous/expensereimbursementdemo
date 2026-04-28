(function () {

    var _expenseService = abp.services.app.expense;

    var currentPage = 1;
    var pageSize = 5;
    var totalCount = 0;
    var allPageData = [];

    function getStatusText(status) {
        if (status === 1) return "Pending";
        if (status === 2) return "Approved";
        if (status === 3) return "Rejected";
        return "";
    }

    function renderRows(data) {

        var rows = "";

        data.forEach(function (x) {

            var actions = "";

            if (x.status === 1) {
                actions = `
                    <button class="btn btn-sm btn-warning btn-edit" data-id="${x.id}">
                        Edit
                    </button>

                    <button class="btn btn-sm btn-danger btn-delete" data-id="${x.id}">
                        Delete
                    </button>`;
            }

            rows += `<tr>
                <td>${x.title}</td>
                <td>${x.expenseType}</td>
                <td>${x.amount}</td>
                <td>${x.expenseDate.substring(0, 10)}</td>
                <td>${getStatusText(x.status)}</td>
                <td>${x.managerComment ?? ''}</td>
                <td>${actions}</td>
            </tr>`;
        });

        $("#expenseTable tbody").html(rows);

        var totalPages = Math.ceil(totalCount / pageSize);
        $("#pageInfo").text("Page " + currentPage + " of " + (totalPages || 1));
    }

    function loadExpenses() {

        _expenseService.getMyExpensesPaged({
            skipCount: (currentPage - 1) * pageSize,
            maxResultCount: pageSize,
            search: $("#txtSearch").val(),
            expenseType: $("#filterType").val(),
            status: $("#filterStatus").val() || null
        }).done(function (result) {

            totalCount = result.totalCount;
            allPageData = result.items;

            renderRows(allPageData);
        });
    }

    $("#btnFilter").click(function () {
        currentPage = 1;
        loadExpenses();
    });

    $("#btnPrev").click(function () {
        if (currentPage > 1) {
            currentPage--;
            loadExpenses();
        }
    });

    $("#btnNext").click(function () {

        var totalPages = Math.ceil(totalCount / pageSize);

        if (currentPage < totalPages) {
            currentPage++;
            loadExpenses();
        }
    });

    $("#btnCreate").click(function () {

        $("#expenseId").val("");
        $("#title").val("");
        $("#expenseType").val("Travel");
        $("#amount").val("");
        $("#expenseDate").val("");

        $("#expenseModal").modal("show");
    });

    $(document).on("click", ".btn-edit", function () {

        var id = $(this).data("id");

        var item = allPageData.find(x => x.id == id);

        $("#expenseId").val(item.id);
        $("#title").val(item.title);
        $("#expenseType").val(item.expenseType);
        $("#amount").val(item.amount);
        $("#expenseDate").val(item.expenseDate.substring(0, 10));

        $("#expenseModal").modal("show");
    });

    $("#btnSaveExpense").click(function () {

        if (!$("#title").val().trim()) {
            abp.notify.warn("Title required");
            return;
        }

        if (!$("#amount").val() || parseFloat($("#amount").val()) <= 0) {
            abp.notify.warn("Amount must be greater than zero");
            return;
        }

        if (!$("#expenseDate").val()) {
            abp.notify.warn("Date required");
            return;
        }

        _expenseService.createOrUpdate({
            id: $("#expenseId").val() || null,
            title: $("#title").val(),
            expenseType: $("#expenseType").val(),
            amount: parseFloat($("#amount").val()),
            expenseDate: $("#expenseDate").val()
        }).done(function () {

            $("#expenseModal").modal("hide");
            if ($("#expenseId").val()) {
                abp.notify.success("Expense updated successfully");
            } else {
                abp.notify.success("Expense created successfully");
            }
            loadExpenses();
        });
    });

    $(document).on("click", ".btn-delete", function () {

        var id = $(this).data("id");

        _expenseService.delete(id).done(function () {
            abp.notify.success("Expense deleted successfully");
            loadExpenses();
        });
    });

    loadExpenses();

})();