function togglePassword(inputId, btn) {
    const input = document.getElementById(inputId);
    const icon = btn.querySelector('i');
    if (input.type === 'password') {
        input.type = 'text';
        icon.classList.remove('bi-eye');
        icon.classList.add('bi-eye-slash');
    } else {
        input.type = 'password';
        icon.classList.remove('bi-eye-slash');
        icon.classList.add('bi-eye');
    }
}

function confirmarAccion(url, mensaje, tipo, titulo) {
    document.getElementById('modalConfirmacionTitulo').innerText = titulo || 'Confirmar acción';
    document.getElementById('modalConfirmacionMensaje').innerText = mensaje;
    document.getElementById('formConfirmacion').action = url;
    const btn = document.getElementById('btnConfirmar');
    if (tipo === 'peligro') {
        btn.className = 'btn btn-danger';
        btn.innerText = 'Eliminar';
    } else {
        btn.className = 'btn btn-warning';
        btn.innerText = 'Confirmar';
    }
    new bootstrap.Modal(document.getElementById('modalConfirmacion')).show();
}