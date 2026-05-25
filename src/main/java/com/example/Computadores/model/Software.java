package com.example.Computadores.model;

import jakarta.persistence.*;
import lombok.Data;
import java.time.LocalDateTime;

@Data // Genera getters, setters, toString, equals y hashCode automáticamente
@Entity
@Table(name = "software")
public class Software {
    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    private int id;
    private String nombre;
    private double version;
    private LocalDateTime fechaLanzamiento;
    private String tipoLicencia;
}