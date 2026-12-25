$(function () {
    var l = abp.localization.getResource('TeacherManagement');
    var teacherService = teacherManagement.teachers.teacher;
    var createModal = new abp.ModalManager(abp.appPath + 'Teachers/CreateModal');
    var editModal = new abp.ModalManager(abp.appPath + 'Teachers/EditModal');
    var canEdit = abp.auth.isGranted('TeacherManagement.Teachers.Edit');
    var canDelete = abp.auth.isGranted('TeacherManagement.Teachers.Delete');
    var renderText = $.fn.dataTable.render.text();
    var filter = '';
    var latestListRequest;

    function getTeachers(input) {
        if (input.sorting) {
            input.sorting = input.sorting.replace(/(^|,)[a-z]/g, function (initial) {
                return initial.toUpperCase();
            });
        }

        $('#TeacherListError').prop('hidden', true);
        var request = teacherService.getList(input);
        latestListRequest = request;
        return request.fail(function () {
            if (latestListRequest === request) {
                $('#TeacherListError').prop('hidden', false);
                dataTable.processing(false);
            }
        });
    }

    var actions = $('<div>', { class: 'tm-row-actions' });
    if (canEdit) {
        actions.append($('<button>', {
            type: 'button', class: 'btn btn-sm btn-outline-primary tm-edit', text: l('Edit')
        }));
    }
    if (canDelete) {
        actions.append($('<button>', {
            type: 'button', class: 'btn btn-sm btn-outline-danger tm-delete', text: l('Delete')
        }));
    }
    var rowActions = actions[0].outerHTML;

    var options = abp.libs.datatables.normalizeConfiguration({
        serverSide: true,
        processing: true,
        paging: true,
        info: true,
        order: [[0, 'asc']],
        searching: false,
        ajax: abp.libs.datatables.createAjax(getTeachers, function () {
            return { filter: filter };
        }),
        columnDefs: [
            {
                title: l('FullName'),
                data: 'fullName',
                render: function (name, type, teacher) {
                    return type === 'display'
                        ? $('<a>', {
                            class: 'tm-record-link',
                            href: abp.appPath + 'Teachers/Detail?id=' + encodeURIComponent(teacher.id),
                            text: name
                        })[0].outerHTML
                        : name;
                }
            },
            {
                title: l('BirthDate'),
                data: 'birthDate',
                className: 'tm-date',
                name: 'BirthDate',
                render: function (value) {
                    return luxon.DateTime.fromISO(value, { setZone: true }).toLocaleString(luxon.DateTime.DATE_SHORT);
                }
            },
            { title: l('Email'), data: 'email', name: 'Email', render: renderText },
            { title: l('PhoneNumber'), type: 'string', data: 'phoneNumber', name: 'PhoneNumber', render: renderText },
            { title: l('Subject'), data: 'subject', name: 'Subject', render: renderText },
            {
                title: l('Actions'),
                className: 'tm-actions',
                visible: canEdit || canDelete,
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
    options.language.emptyTable = l('NoTeachers');
    options.language.zeroRecords = l('NoMatchingRecords');
    var dataTable = $('#TeachersTable').DataTable(options);

    $('#TeachersTable').on('click', '.tm-edit', function () {
        var teacher = dataTable.row($(this).closest('tr')).data();
        editModal.open({ id: teacher.id });
    });

    $('#TeachersTable').on('click', '.tm-delete', function () {
        var teacher = dataTable.row($(this).closest('tr')).data();
        var button = $(this).prop('disabled', true);
        abp.message.confirm(l('TeacherDeletionConfirmationMessage', teacher.fullName))
            .then(function (confirmed) {
                if (confirmed) {
                    return teacherService.delete(teacher.id).then(function () {
                        abp.notify.success(l('DeletedSuccessfully'));
                        dataTable.ajax.reload();
                    });
                }
            }).always(function () {
                button.prop('disabled', false);
            });
    });

    $('#TeacherSearchForm').on('submit', function (event) {
        event.preventDefault();
        filter = $('#TeacherFilter').val().trim();
        dataTable.settings()[0].oLanguage.sEmptyTable = l(filter ? 'NoMatchingRecords' : 'NoTeachers');
        dataTable.ajax.reload();
    });

    createModal.onResult(function () {
        abp.notify.success(l('CreatedSuccessfully'));
        dataTable.ajax.reload();
    });

    editModal.onResult(function () {
        abp.notify.success(l('SavedSuccessfully'));
        dataTable.ajax.reload(false);
    });

    $('#NewTeacherButton').on('click', function (event) {
        event.preventDefault();
        createModal.open();
    });
});
