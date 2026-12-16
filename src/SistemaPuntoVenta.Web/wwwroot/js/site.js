// Colmado JRG - scripts generales.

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

// Ordenar tablas: al hacer clic en un encabezado se ordena por esa columna;
// otro clic invierte el orden. Los números y las fechas se comparan como tales.
// Una celda puede traer data-orden="valor" para decidir cómo se ordena.
document.querySelectorAll('table[data-ordenable]').forEach(function (tabla) {
    var cuerpo = tabla.tBodies[0];
    var encabezados = Array.from(tabla.tHead.rows[0].cells);

    var valorDe = function (fila, i) {
        var celda = fila.cells[i];
        if (!celda) return '';
        if (celda.dataset.orden !== undefined) return celda.dataset.orden;
        return celda.textContent.trim();
    };

    // Convierte "RD$ 1,234.50", "1,5" o "+3 unidad" en número; devuelve null si no lo es.
    var comoNumero = function (texto) {
        var m = texto.replace(/RD\$|\s/g, '').match(/^[+-]?[\d,]*\.?\d+/);
        if (!m || m[0].length < texto.replace(/RD\$|\s/g, '').length * 0.5) return null;
        return parseFloat(m[0].replace(/,/g, ''));
    };

    var fechaDe = function (texto) {
        var m = texto.match(/^(\d{2})\/(\d{2})\/(\d{4})(?:\s+(\d{2}):(\d{2}))?$/);
        return m ? Number(m[3] + m[2] + m[1] + (m[4] || '00') + (m[5] || '00')) : null;
    };

    var normalizar = function (t) {
        return t.toLowerCase().normalize('NFD').replace(/[\u0300-\u036f]/g, '');
    };

    encabezados.forEach(function (th, i) {
        if (th.querySelector('.visually-hidden') && th.textContent.trim() === th.querySelector('.visually-hidden').textContent.trim()) return;
        th.dataset.col = i;
        th.tabIndex = 0;
        th.setAttribute('role', 'columnheader');
        th.title = 'Ordenar por esta columna';

        var ordenar = function () {
            var asc = th.getAttribute('aria-sort') !== 'ascending';
            encabezados.forEach(function (h) { h.removeAttribute('aria-sort'); });
            th.setAttribute('aria-sort', asc ? 'ascending' : 'descending');

            // La fila "No hay resultados" (si existe) no se mueve.
            var filas = Array.from(cuerpo.rows).filter(function (f) { return f.cells.length > 1 || f.cells[0].dataset.orden !== undefined; });
            var resto = Array.from(cuerpo.rows).filter(function (f) { return filas.indexOf(f) < 0; });
            var valores = filas.map(function (f) { return valorDe(f, i); });
            var numerico = valores.every(function (v) { return v === '' || v === '—' || comoNumero(v) !== null; });
            var fechas = !numerico && valores.every(function (v) { return v === '' || v === '—' || fechaDe(v) !== null; });

            var clave = function (v) {
                if (numerico) return v === '' || v === '—' ? -Infinity : comoNumero(v);
                if (fechas) return v === '' || v === '—' ? -Infinity : fechaDe(v);
                return normalizar(v);
            };

            filas.sort(function (a, b) {
                var x = clave(valorDe(a, i)), y = clave(valorDe(b, i));
                var r = (typeof x === 'string') ? x.localeCompare(y, 'es', { numeric: true }) : (x < y ? -1 : x > y ? 1 : 0);
                return asc ? r : -r;
            });
            filas.forEach(function (f) { cuerpo.appendChild(f); });
            resto.forEach(function (f) { cuerpo.appendChild(f); });
        };

        th.addEventListener('click', ordenar);
        th.addEventListener('keydown', function (e) {
            if (e.key === 'Enter' || e.key === ' ') { e.preventDefault(); ordenar(); }
        });
    });
});
