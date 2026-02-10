<?php

namespace App\Http\Controllers;

use Illuminate\Http\Request;
use App\Models\Objectif;

class ObjectifController extends Controller
{
    //
    public function index(Request $request)
    {
        // cette méthode permet de récupérer la liste des objectifs et appel la méthode getObjectifs
        // de la classe Objectif
        $keyword = $request->query('keyword');
        $objectifs = Objectif::getObjectifs($keyword);
        return response()->json($objectifs);
    }

    public function store(Request $request)
    {
        // cette méthode permet de créer un objectif et appel la méthode createObjectif
        $objectif = Objectif::createObjectif($request->all());
        return response()->json($objectif, 201);
    }

    public function show($id)
    {
        // cette méthode permet de récupérer un objectif par son id et appel la méthode getObjectif
        $objectif = Objectif::getObjectif($id);
        if ($objectif) {
            return response()->json($objectif);
        } else {
            return response()->json(['message' => 'Objectif not found'], 404);
        }
    }

    public function update(Request $request, $id)
    {
        // cette méthode permet de mettre à jour un objectif et appel la méthode updateObjectif
        $objectif = Objectif::updateObjectif($id, $request->all());
        if ($objectif) {
            return response()->json($objectif);
        } else {
            return response()->json(['message' => 'Objectif not found'], 404);
        }
    }

    public function destroy($id)
    {
        // cette méthode permet de supprimer un objectif et appel la méthode deleteObjectif
        $success = Objectif::deleteObjectif($id);
        if ($success) {
            return response()->json(['message' => 'Objectif deleted']);
        } else {
            return response()->json(['message' => 'Objectif not found'], 404);
        }
    }
}
