<?php

declare(strict_types=1);

require_once __DIR__ . '/lib/runtime.php';

$metadata = netpulse_metadata();
netpulse_json([
    'version' => $metadata['version'],
    'build' => $metadata['build'],
    'runtime' => $metadata['runtime'],
    'deployment' => $metadata['deployment'],
]);
