$(function () {
    var l = abp.localization.getResource('TeacherManagement');
    var teacherId = $('#StudentsSection').data('teacher-id');
    var studentService = teacherManagement.students.student;
    var createModal = new abp.ModalManager(abp.appPath + 'Teachers/CreateStudentModal');
    var canDelete = abp.auth.isGranted('TeacherManagement.Students.Delete');
    var renderText = $.fn.dataTable.render.text();
    var filter = '';
    var latestListRequest;

    function getStudents(input) {
        if (input.sorting) {
            input.sorting = input.sorting.replace(/(^|,)[a-z]/g, function (initial) {
                return initial.toUpperCase();
            });
        }

        $('#StudentListError').prop('hidden', true);
        var request = studentService.getList(input);
        latestListRequest = request;
        return request.fail(function () {
            if (latestListRequest === request) {
                $('#StudentListError').prop('hidden', false);
                dataTable.processing(false);
            }
        });
    }

    var rowActions = $('<div>', { class: 'tm-row-actions' }).append($('<button>', {
        type: 'button', class: 'btn btn-sm btn-outline-danger tm-delete', text: l('Delete')
    }))[0].outerHTML;

    var options = abp.libs.datatables.normalizeConfiguration({
        serverSide: true,
        processing: true,
        paging: true,
        info: true,
        order: [[0, 'asc']],
        searching: false,
        ajax: abp.libs.datatables.createAjax(getStudents, function () {
            return { teacherId: teacherId, filter: filter };
        }),
        columnDefs: [
            { title: l('FullName'), data: 'fullName', render: renderText },
            {
                title: l('BirthDate'),
                data: 'birthDate',
                className: 'tm-date',
                render: function (value) {
                    return luxon.DateTime.fromISO(value, { setZone: true }).toLocaleString(luxon.DateTime.DATE_SHORT);
                }
            },
            { title: l('Email'), data: 'email', render: renderText },
            { title: l('PhoneNumber'), type: 'string', data: 'phoneNumber', render: renderText },
            {
                title: l('Actions'),
                className: 'tm-actions',
                visible: canDelete,
                orderable: false,
                data: null,
                render: function (record, type) {
                    return type === 'display' ? rowActions : '';
                }
            }
        ]
    });
    options.scrollX = false;
    options.responsive = false;
    options.autoWidth = false;
    // ABP supplies a legacy dom value that takes precedence over DataTables 2 layout.
    options.dom = null;
    options.layout = {
        topStart: 'info',
        topEnd: null,
        bottomStart: 'pageLength',
        bottomEnd: 'paging'
    };
    options.language.emptyTable = l('NoStudents');
    options.language.zeroRecords = l('NoMatchingRecords');
    var dataTable = $('#StudentsTable').DataTable(options);

    $('#StudentsTable').on('click', '.tm-delete', function () {
        var student = dataTable.row($(this).closest('tr')).data();
        var button = $(this).prop('disabled', true);
        abp.message.confirm(l('StudentDeletionConfirmationMessage', student.fullName))
            .then(function (confirmed) {
                if (confirmed) {
                    return studentService.delete(student.id).then(function () {
                        abp.notify.success(l('DeletedSuccessfully'));
                        dataTable.ajax.reload();
                    });
                }
            }).always(function () {
                button.prop('disabled', false);
            });
    });

    $('#StudentSearchForm').on('submit', function (event) {
        event.preventDefault();
        filter = $('#StudentFilter').val().trim();
        dataTable.settings()[0].oLanguage.sEmptyTable = l(filter ? 'NoMatchingRecords' : 'NoStudents');
        dataTable.ajax.reload();
    });

    createModal.onResult(function () {
        abp.notify.success(l('CreatedSuccessfully'));
        dataTable.ajax.reload();
    });

    $('#NewStudentButton').on('click', function (event) {
        event.preventDefault();
        createModal.open({ teacherId: teacherId });
    });
});
