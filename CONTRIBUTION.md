# Cómo Contribuir en el Juego?

Para poder contribuir de manera organizada con el repositorio de Github del juego sin que se vea muy perjudicada el progreso del resto de integrantes y del código principal realizará de la siguiente manera:

## Uso de Pull Request:

Antes de integrar tú aporte/contribución al código del juego se debe de crear una `Pull Request` y esperar la aprobación de los revisores para aprobar integrar el aporte, esto se tiene que hacer para evitar que se integre código erroneo o posibles eliminaciones no deseadas al código principal del juego.

## Uso de ramas:

Cada vez que se vaya a hacer una contribución con respecto al juego, que sea categorizado en alguna de las siguientes categorías: 

- `Tareas de trello`
- `Arreglo de bugs`
- `Documentación`
- `integraciones no programadas en el tablero (acordado por los integrantes del proyecto)`

Tendrán una etiqueta para dividir dichas contribuciones e identificar de qué consiste el cambio que está haciendo la rama.

| **Categoría de la rama** | **Nombre de la etiqueta** |
| --- | --- |
| `Tareas de trello` | `Task/Nombre-de-la-Tarjeta-de-Trello` |
| `Arreglo de bugs` | `Fix/Nombre-del-bug-que-se-arreglará` |
| `Documentación` | `Docs/Nombre-de-lo-que-se-documenta` |
| `integraciones no programadas en el tablero` | `feat/Nombre-de-la-integración` |

## Pasos para preparar el entorno de juego:

### Si ya tienes el proyecto importado en unity y no está vinculado al proyecto:

Abres la terminal y te úbicas en la carpeta del proyecto (puedes también abrirlo en el editor de código como visual studio y usar su terminal):

```bash
    git init
    git branch -M "nombre-rama"
    git add remote origin https://github.com/DCM-Corporation/Game-1.git
```

### Antes de empezar a editar:

Se deben de actualizar las ramas locales antes de empezar a hacer algún cambio en el código:

```bash
    git checkout develop
    git pull origin develop
```

Lo mismo se realiza con la rama principal (main).
### Añadir una contribución al repositorio:

Después de realizar algún cambio en el proyecto, abres la terminal y te úbicas en la carpeta del proyecto (puedes también abrirlo en el editor de código como visual studio y usar su terminal):

```bash
    git add . #También puedes agregar solo archivos en especificos reemplazando el . y añadiendo la ubicación del archivo/carpeta
    git commit -m "nombre del cambio realizado"
    git push -u origin develop
```

## Notas para tener en cuenta:

- Todas las `Pull Requests` deben de ir dirigidas a la rama develop (desarrollo) para que no interfiera con el código principal.

- Cada vez que se termine un sprint y el código permanezca sin errores se realizará una `Pull Requests` hacía la rama principal.

- Las revisiones de las `Pull Requests` que sean dirigidas hacía `develop` deben de ser revisadas y aprobadas por almenos 2 revisores establecidos.

- Para que se pueda integrar la `Pull Requests` hacía main debe de ser aprobado por 2 de los 3 revisores.
