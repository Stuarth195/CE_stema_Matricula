% ============================================================
% POLITICA ACADEMICA - CEmestre (Etapa 3)
% ============================================================

% 1. Porcentaje maximo de creditos totales permitidos por carrera.
%    Se configura en 100 para permitir horarios de una sola carrera;
%    puede reducirse (ej. 75 u 80) para exigir balance entre carreras.
max_porcentaje('Ingeniería en Computadores', 100).
max_porcentaje('Ingeniería en Computación', 100).

% 2. Maximo de cursos permitidos de una misma area academica.
max_cursos_area(2).

% 3.1Incompatibilidades internas de Ingeniería en Computadores (carga práctica simultánea)
incompatibles('CE1109', 'CE1110').  % Circuitos Analógicos vs Análisis de Señales Mixtas (B6)
incompatibles('CE4303', 'CE1112').  % Principios de Sistemas Operativos vs Taller de Señales Mixtas (B7)
incompatibles('CE1113', 'CE5301').  % Sistemas Empotrados vs Redes de Computadores (B8)


% 4. Maximo de semestres de diferencia entre el curso mas bajo y mas alto de la combinacion
max_dispersion_bloques(2).