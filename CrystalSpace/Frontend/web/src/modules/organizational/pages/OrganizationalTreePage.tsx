import React, { useState } from 'react';
import { Network } from 'lucide-react';
import { OrganizationalTree } from '../../../core/ui/OrganizationalTree';
import type { DepartmentHierarchy } from '../api/organizationalUnitsApi';
import { Card } from '../../../core/ui';

export const OrganizationalTreePage: React.FC = () => {
  const [selectedUnit, setSelectedUnit] = useState<DepartmentHierarchy | null>(null);

  return (
    <div style={{ display: 'flex', flexDirection: 'column', gap: 'var(--space-5)' }}>
      <header style={{ display: 'flex', alignItems: 'center', justifyContent: 'space-between', flexWrap: 'wrap', gap: 'var(--space-3)' }}>
        <div>
          <h1 className="page-title">Organization tree</h1>
          <p style={{ color: 'var(--text-secondary)', marginTop: 'var(--space-1)' }}>
            Explore departments, teams and sub-teams.
          </p>
        </div>
      </header>
      <OrganizationalTree onNodeSelect={setSelectedUnit} />
      {selectedUnit && (
        <Card>
          <div style={{ display: 'flex', alignItems: 'center', gap: 'var(--space-3)' }}>
            <Network size={20} color="var(--color-primary-action)" />
            <div>
              <h2 className="section-title">{selectedUnit.name}</h2>
              <div className="form-hint">
                {selectedUnit.unit_type} · {selectedUnit.code}
                {selectedUnit.description ? ` · ${selectedUnit.description}` : ''}
              </div>
            </div>
          </div>
        </Card>
      )}
    </div>
  );
};

export default OrganizationalTreePage;
