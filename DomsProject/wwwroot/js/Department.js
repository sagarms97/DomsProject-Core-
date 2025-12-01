var dataTable;

$(document).ready(function () {
    loadDataTable();
});

function loadDataTable() {
    dataTable = $('#tblData').DataTable({
        responsive: true,
        autoWidth: false,
        "ajax": {
            url: '/admin/department/getall'
        },

        "columns": [
            {"data": null,
                "render": function (data, type, row, meta) {
                    return meta.row + 1;   // Auto SL No
                },
                "width": "5%"
            },
            { data: 'departmentName', "width": "15%" },
            { data: 'departmentCode', "width": "15%" },
            { data: 'createdBy', "width": "15%" },
            { data: 'status', "width": "15%" },
            /*{ data: 'category.name', "width": "15%" },*/
            {
                data: 'departmentID',
                "render": function (data) {
                    return `<div class="w-75 btn-group" role="group">
                        <a href="/admin/department/addDepartment?id=${data}" class="btn btn-primary mx-2"><i class="bi bi-pencil-square"></i>Edit</a>
                      
                        <a onClick=Delete('/admin/department/delete/${data}') class="btn btn-danger mx-2"><i class="bi bi-trash-fill"></i>Delete</a>
                    </div>`
                }
            }
        ]
    });
}



function Delete(url) {
    Swal.fire({
        title: "Are you sure?",
        text: "You won't be able to revert this!",
        icon: "warning",
        showCancelButton: true,
        confirmButtonColor: "#3085d6",
        cancelButtonColor: "#d33",
        confirmButtonText: "Yes, delete it!"
    }).then((result) => {
        if (result.isConfirmed) {
            $.ajax({
                url: url,
                type: 'DELETE',
                success: function (data) {
                    dataTable.ajax.reload(),
                        toastr.success(data.message);
                }
            });
        }
    });
}