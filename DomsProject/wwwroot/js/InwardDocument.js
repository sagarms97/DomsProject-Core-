var inwardTable;
var forwardTable;

$(document).ready(function () {
    loadDataTable();
    loadForwardDataTable();
});

function loadDataTable() {
    inwardTable = $('#tblData').DataTable({
        responsive: true,
        autoWidth: false,
        "ajax": {
            url: '/admin/inwardMaster/getall'
        },

        "columns": [
            {
                "data": null,
                "render": function (data, type, row, meta) {
                    return meta.row + 1;   // Auto SL No
                },
                "width": "5%"
            },
            { data: 'inwardNo', "width": "10%" },
            { data: 'receivedFrom', "width": "15%" },
            { data: 'quantity', "width": "15%" },
            { data: 'subject', "width": "25%" },
            { data: 'priority', "width": "5%" },
            {
                data: 'inwardID',
                "render": function (data) {
                    return `<div class="w-75 btn-group" role="group">
                        <a href="/admin/inwardMaster/addInward?id=${data}" class="btn btn-primary mx-2"><i class="bi bi-pencil-square"></i>Edit</a>
                      
                        <a onClick=Delete('/admin/inwardMaster/delete/${data}', 'inward')" class="btn btn-danger mx-2"><i class="bi bi-trash-fill"></i>Delete</a>
                    </div>`
                }
            }
        ]
    });
}

//function loadForwardDataTable() {
//    forwardTable = $('#tblForwardData').DataTable({
//        responsive: true,
//        autoWidth: false,
//        "ajax": {
//            url: '/admin/inwardMaster/getforwarddataall'
//        },

//        "columns": [
//            {
//                "data": null,
//                "render": function (data, type, row, meta) {
//                    return meta.row + 1;   // Auto SL No
//                },
//                "width": "5%"
//            },
//            { data: 'inwardNo', "width": "10%" },
//            { data: 'departmentMaster.departmentName', "width": "15%" },
//            { data: 'deptMembers.firstName', "width": "15%" },
//            { data: 'remarks', "width": "35%" },
//            {
//                data: 'forwardId',
//                "render": function (data) {
//                    return `<div class="w-75 btn-group" role="group">
                      
//                        <a onClick=Delete('/admin/inwardMaster/delete/${data}', 'forward')" class="btn btn-danger mx-2"><i class="bi bi-trash-fill"></i>Delete</a>
//                    </div>`
//                }
//            }
//        ]
//    });
//}

function Delete(url, table) {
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
                 /*   dataTable.ajax.reload(),*/
                     if (table === 'inward') inwardTable.ajax.reload();
                    else if (table === 'forward') forwardTable.ajax.reload();
                        toastr.success(data.message);
                }
            });
        }
    });
}