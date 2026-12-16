// Colmado POS - scripts generales.

// Búsqueda en tablas: un <input data-filtro="idDeLaTabla"> oculta las filas
// que no contienen el texto escrito. Solo filtra lo que ya está en pantalla;
// no consulta la base de datos.
document.querySelectorAll('input[data-filtro]').forEach(function (campo) {
    var tabla = document.getElementById(campo.dataset.filtro);
    if (!tabla) return;

    var filas = Array.from(tabla.tBodies[0].rows);
    var contador = document.querySelector('[data-contador="' + campo.dataset.filtro + '"]');
    var sinResultados = document.createElement('tr');
    sinResultados.hidden = true;
    sinResultados.innerHTML = '<td colspan="' + tabla.tHead.rows[0].cells.length + '" class="text-center text-muted py-4">No hay resultados para esa búsqueda.</td>';
    tabla.tBodies[0].appendChild(sinResultados);

    var normalizar = function (texto) {
        return texto.toLowerCase().normalize('NFD').replace(/[\u0300-\u036f]/g, '');
    };

    campo.addEventListener('input', function () {
        var buscado = normalizar(campo.value.trim());
        var visibles = 0;
        filas.forEach(function (fila) {
            var coincide = normalizar(fila.textContent).includes(buscado);
            fila.hidden = !coincide;
            if (coincide) visibles++;
        });
        sinResultados.hidden = visibles > 0;
        if (contador) contador.textContent = buscado ? visibles + ' de ' + filas.length : contador.dataset.original;
    });

    if (contador) contador.dataset.original = contador.textContent;
});
