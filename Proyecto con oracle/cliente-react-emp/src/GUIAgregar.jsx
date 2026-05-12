import { useState } from "react";
import ComputadorService from "./ComputadorService";
import { Computador } from "./Computador";
import { Periferico } from "./Periferico";

function GUIAgregar({ onMensaje }) {

  var [codigo, setCodigo] = useState("");
  var [marca, setMarca] = useState("");
  var [fecha, setFecha] = useState("");
  var [estado, setEstado] = useState("Bueno");
  var [portatil, setPortatil] = useState(false);
  var [costo, setCosto] = useState("");

  var [nombrePeriferico, setNombrePeriferico] = useState("");
  var [tipoPeriferico, setTipoPeriferico] = useState("Entrada");
  var [listaPerifericosLocal, setListaPerifericosLocal] = useState([]);
  function handleAgregarPeriferico() {
    if (nombrePeriferico === "") {
      onMensaje("Ingrese el nombre del periferico.", "error");
      return;
    }

    var nuevo = new Periferico(0, nombrePeriferico, tipoPeriferico, true);
    var nuevaLista = [];
    for (var i = 0; i < listaPerifericosLocal.length; i++) {
      nuevaLista.push(listaPerifericosLocal[i]);
    }
    nuevaLista.push(nuevo);
    setListaPerifericosLocal(nuevaLista);
    setNombrePeriferico("");
    setTipoPeriferico("Entrada");
  }

  function handleQuitarPeriferico(index) {
    var nuevaLista = [];
    for (var i = 0; i < listaPerifericosLocal.length; i++) {
      if (i !== index) {
        nuevaLista.push(listaPerifericosLocal[i]);
      }
    }
    setListaPerifericosLocal(nuevaLista);
  }

  async function handleGuardar() {
    if (codigo === "" || marca === "") {
      onMensaje("El codigo y la marca son obligatorios.", "error");
      return;
    }

    var computador = new Computador(
      0,
      marca,
      fecha !== "" ? fecha + ":00" : new Date().toISOString().slice(0, 19),
      estado,
      portatil,
      parseFloat(costo) || 0,
      listaPerifericosLocal,
      true
    );

    var resultado = await ComputadorService.agregar(computador);

    if (resultado === true) {
      onMensaje("Computador agregado correctamente.", "exito");
      handleLimpiar();
    } else {
      onMensaje("Error al agregar el computador.", "error");
    }
  }

  function handleLimpiar() {
    setCodigo("");
    setMarca("");
    setFecha("");
    setEstado("Bueno");
    setPortatil(false);
    setCosto("");
    setNombrePeriferico("");
    setTipoPeriferico("Entrada");
    setListaPerifericosLocal([]);
    setContadorIdLocal(1);
  }

  return (
    <div className="ventana">
      <h2>Agregar Computador</h2>

      <div className="fila">
        <div className="grupo">
          <label>Codigo *</label>
          <input type="number" value={codigo} onChange={function(e) { setCodigo(e.target.value); }} placeholder="Ej: 101" />
        </div>
        <div className="grupo">
          <label>Marca *</label>
          <input type="text" value={marca} onChange={function(e) { setMarca(e.target.value); }} placeholder="Ej: Dell" />
        </div>
      </div>

      <div className="fila">
        <div className="grupo">
          <label>Fecha de Fabricacion</label>
          <input type="datetime-local" value={fecha} onChange={function(e) { setFecha(e.target.value); }} />
        </div>
        <div className="grupo">
          <label>Estado</label>
          <select value={estado} onChange={function(e) { setEstado(e.target.value); }}>
            <option value="Bueno">Bueno</option>
            <option value="Regular">Regular</option>
            <option value="Malo">Malo</option>
          </select>
        </div>
      </div>

      <div className="fila">
        <div className="grupo">
          <label>Costo Mantenimiento</label>
          <input type="number" value={costo} onChange={function(e) { setCosto(e.target.value); }} placeholder="Ej: 150000" />
        </div>
      </div>

      <div className="grupo">
        <label>
          <input type="checkbox" checked={portatil} onChange={function(e) { setPortatil(e.target.checked); }} />
          {" "}Es portatil?
        </label>
      </div>

      <hr style={{ margin: "20px 0", borderColor: "#dee2e6" }} />
      <h3 style={{ color: "#1a1a2e", marginBottom: "12px" }}>Perifericos</h3>

      <div className="fila">
        <div className="grupo">
          <label>Nombre del Periferico</label>
          <input type="text" value={nombrePeriferico} onChange={function(e) { setNombrePeriferico(e.target.value); }} placeholder="Ej: Teclado mecanico" />
        </div>
        <div className="grupo">
          <label>Tipo</label>
          <select value={tipoPeriferico} onChange={function(e) { setTipoPeriferico(e.target.value); }}>
            <option value="Entrada">Entrada</option>
            <option value="Salida">Salida</option>
            <option value="Almacenamiento">Almacenamiento</option>
            <option value="Otro">Otro</option>
          </select>
        </div>
        <div className="grupo" style={{ justifyContent: "flex-end" }}>
          <label>&nbsp;</label>
          <button className="btn-verde" onClick={handleAgregarPeriferico}>Agregar</button>
        </div>
      </div>

      {listaPerifericosLocal.length > 0 && (
        <div style={{ overflowX: "auto", marginTop: "10px" }}>
          <table className="tabla">
            <thead>
              <tr>
                <th>ID</th>
                <th>Nombre</th>
                <th>Tipo</th>
                <th>Quitar</th>
              </tr>
            </thead>
            <tbody>
              {listaPerifericosLocal.map(function(p, index) {
                return (
                  <tr key={index}>
                    <td>{p.id}</td>
                    <td>{p.nombre}</td>
                    <td>{p.tipo}</td>
                    <td>
                      <button className="btn-rojo" style={{ padding: "3px 10px", fontSize: "12px" }}
                        onClick={function() { handleQuitarPeriferico(index); }}>
                        Quitar
                      </button>
                    </td>
                  </tr>
                );
              })}
            </tbody>
          </table>
        </div>
      )}

      <div className="botones" style={{ marginTop: "20px" }}>
        <button className="btn-azul" onClick={handleGuardar}>Guardar Computador</button>
        <button className="btn-gris" onClick={handleLimpiar}>Limpiar</button>
      </div>
    </div>
  );
}

export default GUIAgregar;
