package com.example.Computadores.Controller;

import com.example.Computadores.model.Software;
import com.example.Computadores.repository.SoftwareRepository;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.http.ResponseEntity;
import org.springframework.web.bind.annotation.*;
import java.util.List;

@RestController
@RequestMapping("/api/software")
@CrossOrigin(origins = "*") // Permite la comunicación con tu frontend
public class SoftwareController {

    @Autowired
    private SoftwareRepository repository;

    @GetMapping
    public List<Software> listar() { return repository.findAll(); }

    @PostMapping
    public Software crear(@RequestBody Software s) { return repository.save(s); }
}