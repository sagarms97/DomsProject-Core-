var dataTable;

$(document).ready(function () {
    loadDataTable();
});

function loadDataTable() {
    dataTable = $('#tblData').DataTable({
        responsive: true,
        autoWidth: false,
        "ajax": {
            url: '/admin/departmentMember/getall'
        },

        "columns": [
            {
                "data": null,
                "render": function (data, type, row, meta) {
                    return meta.row + 1;   // Auto SL No
                },
                "width": "5%"
            },
            {
                data: 'photoPath',
                "render": function (data) {
                    if (!data) {
                        return `<img src="/Images/no-image.png" width="50" class="rounded-circle" />`;
                    }
                    return `<img src="${data}" width="50" class="rounded-circle" />`;
                },
                "width": "5%"
            },
            { data: 'departmentMaster.departmentName', "width": "15%" },
            { data: 'firstName', "width": "15%" },
            { data: 'lastName', "width": "15%" },
            /* { data: 'memberType', "width": "10%" },*/
            {
                data: 'memberType',
                "render": function (data) {
                    if (data === 'P') return 'Permanent';
                    if (data === 'T') return 'Temporary';
                    return data; // fallback
                },
                "width": "10%"
},
            { data: 'status', "width": "15%" },
            
            {
                data: 'memberId',
                "render": function (data) {
                    return `<div class="w-85 btn-group" role="group">
                        <a href="/admin/departmentMember/addMember?id=${data}" class="btn btn-primary mx-2"><i class="bi bi-pencil-square"></i></a>
                      
                        <a onClick=Delete('/admin/departmentMember/delete/${data}') class="btn btn-danger mx-2"><i class="bi bi-trash-fill"></i></a>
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