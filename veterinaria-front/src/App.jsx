import { useState, useEffect } from "react";
import axios from "axios";

function App() {

  const API = "https://localhost:7260/api/Mascota";

  const [mascota, setMascota] = useState({
    IdMascota: 0,
    NombreMascota: "",
    Especie: "",
    Raza: "",
    Dueño: null
  });

  const [mascotas, setMascotas] = useState([]);

  useEffect(() => {
    obtenerMascotas();
  }, []);

  const obtenerMascotas = async () => {
    try {
      const res = await axios.get(API);
      setMascotas(res.data);
    } catch (error) {
      console.log(error);
    }
  };

  const cambiar = (e) => {
    setMascota({
      ...mascota,
      [e.target.name]: e.target.value
    });
  };

  const guardar = async () => {
    try {

      await axios.post(API, mascota);

      alert("Mascota registrada");

      setMascota({
        IdMascota: 0,
        NombreMascota: "",
        Especie: "",
        Raza: "",
        Dueño: null
      });

      obtenerMascotas();

    } catch (error) {
      console.log(error);
      alert("Error");
    }
  };

  return (
    <>
      <nav className="navbar navbar-dark bg-primary shadow">
        <div className="container">
          <span className="navbar-brand fw-bold fs-3">
            Veterinaria San Martín
          </span>
        </div>
      </nav>

      <div
        className="container py-5"
      >

        <div className="row">

          <div className="col-lg-4">

            <div className="card shadow-lg border-0">

              <div className="card-header bg-success text-white">
                <h4 className="mb-0">
                  Registrar Mascota
                </h4>
              </div>

              <div className="card-body">

                <input
                  className="form-control mb-3"
                  name="IdMascota"
                  placeholder="ID"
                  value={mascota.IdMascota}
                  onChange={cambiar}
                />

                <input
                  className="form-control mb-3"
                  name="NombreMascota"
                  placeholder="Nombre"
                  value={mascota.NombreMascota}
                  onChange={cambiar}
                />

                <input
                  className="form-control mb-3"
                  name="Especie"
                  placeholder="Especie"
                  value={mascota.Especie}
                  onChange={cambiar}
                />

                <input
                  className="form-control mb-3"
                  name="Raza"
                  placeholder="Raza"
                  value={mascota.Raza}
                  onChange={cambiar}
                />

                <button
                  className="btn btn-success w-100"
                  onClick={guardar}
                >
                  Guardar Mascota
                </button>

              </div>

            </div>

          </div>

          <div className="col-lg-8">

            <div className="card shadow-lg border-0">

              <div className="card-header bg-dark text-white">
                <h4 className="mb-0">
                  Mascotas Registradas
                </h4>
              </div>

              <div className="card-body">

                <table className="table table-hover align-middle">

                  <thead className="table-primary">

                    <tr>
                      <th>ID</th>
                      <th>Nombre</th>
                      <th>Especie</th>
                      <th>Raza</th>
                      <th>Acciones</th>
                    </tr>

                  </thead>

                  <tbody>

                    {mascotas.map((m) => (

                      <tr key={m.idMascota}>

                        <td>{m.idMascota}</td>
                        <td>{m.nombreMascota}</td>
                        <td>{m.especie}</td>
                        <td>{m.raza}</td>

                        <td>

                          <button
                            className="btn btn-warning btn-sm me-2"
                          >
                            Editar
                          </button>

                          <button
                            className="btn btn-danger btn-sm"
                          >
                            Eliminar
                          </button>

                        </td>

                      </tr>

                    ))}

                  </tbody>

                </table>

              </div>

            </div>

          </div>

        </div>

      </div>
    </>
  );
}

export default App;