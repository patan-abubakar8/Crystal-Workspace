import React, { useMemo, useState } from 'react';
import { useQuery } from '@tanstack/react-query';
import { organizationalUnitsApi } from '../../modules/organizational/api/organizationalUnitsApi';
import type { DepartmentHierarchy } from '../../modules/organizational/api/organizationalUnitsApi';
import { queryKeys } from '../api/queryClient';
import {
  ChevronRight,
  ChevronDown,
  Search,
  Building2,
  Users,
  FolderTree,
  UserRound,
} from 'lucide-react';

/**
 * OrganizationalTree — Interactive hierarchical visualization.
 *
 * Organization → Departments → Teams → Sub-teams (any nesting depth).
 * Supports expand/collapse (per node, all, none), search with highlighted
 * matches, employee counts, leadership badges and contextual node actions.
 */

interface OrganizationalTreeProps {
  onNodeSelect?: (node: DepartmentHierarchy) => void;
  onAddChild?: (parent: DepartmentHierarchy) => void;
  onAssignLead?: (node: DepartmentHierarchy) => void;
}

const EMPTY_TREE: DepartmentHierarchy[] = [];

const flatten = (
  nodes: DepartmentHierarchy[],
  depth = 0
): Array<{ node: DepartmentHierarchy; depth: number }> => {
  const out: Array<{ node: DepartmentHierarchy; depth: number }> = [];
  for (const node of nodes) {
    out.push({ node, depth });
    if (node.children && node.children.length > 0) {
      out.push(...flatten(node.children, depth + 1));
    }
  }
  return out;
};

export const OrganizationalTree: React.FC<OrganizationalTreeProps> = ({
  onNodeSelect,
  onAddChild,
  onAssignLead,
}) => {
  const [searchQuery, setSearchQuery] = useState('');
  const [collapsed, setCollapsed] = useState<Set<number>>(new Set());

  const hierarchyQuery = useQuery({
    queryKey: queryKeys.organizationalUnits.hierarchy,
    queryFn: organizationalUnitsApi.getHierarchy,
  });
  const tree = hierarchyQuery.data ?? EMPTY_TREE;
  const loading = hierarchyQuery.isLoading;

  const flat = useMemo(() => flatten(tree), [tree]);

  const query = searchQuery.trim().toLowerCase();
  const visibleIds = useMemo(() => {
    if (!query) return null as Set<number> | null;
    const matched = new Set<number>();
    const markAncestors = (nodes: DepartmentHierarchy[], parents: number[]) => {
      for (const n of nodes) {
        const hit =
          n.name.toLowerCase().includes(query) ||
          (n.code ?? '').toLowerCase().includes(query);
        if (hit) {
          matched.add(n.id);
          parents.forEach((p) => matched.add(p));
        }
        if (n.children) markAncestors(n.children, [...parents, n.id]);
      }
    };
    markAncestors(tree, []);
    return matched;
  }, [tree, query]);

  const toggle = (id: number) => {
    setCollapsed((prev) => {
      const next = new Set(prev);
      if (next.has(id)) next.delete(id);
      else next.add(id);
      return next;
    });
  };

  const expandAll = () => setCollapsed(new Set());
  const collapseAll = () =>
    setCollapsed(
      new Set(
        flat.filter((f) => f.node.children && f.node.children.length > 0).map((f) => f.node.id)
      )
    );

  const highlight = (text: string) => {
    if (!query) return text;
    const idx = text.toLowerCase().indexOf(query);
    if (idx === -1) return text;
    return (
      <>
        {text.slice(0, idx)}
        <mark className="tree-match">{text.slice(idx, idx + query.length)}</mark>
        {text.slice(idx + query.length)}
      </>
    );
  };

  const unitIcon = (type: string) => {
    if (type === 'department') return <Building2 size={14} strokeWidth={2} />;
    if (type === 'team') return <Users size={14} strokeWidth={2} />;
    return <FolderTree size={14} strokeWidth={2} />;
  };

  if (loading) {
    return (
      <div className="card" style={{ padding: '2.5rem', textAlign: 'center', color: 'var(--text-secondary)' }}>
        Loading organizational tree…
      </div>
    );
  }

  if (flat.length === 0) {
    if (hierarchyQuery.isError) {
      const statusCode = (hierarchyQuery.error as { statusCode?: number }).statusCode;
      return (
        <div className="card" role="alert" style={{ padding: '2rem', color: 'var(--text-secondary)' }}>
          <strong style={{ color: 'var(--text-primary)' }}>
            {statusCode === 404
              ? 'Organizational hierarchy API is not available yet.'
              : 'Could not load the organizational hierarchy.'}
          </strong>
          <p style={{ margin: '0.5rem 0 1rem' }}>
            {(hierarchyQuery.error as Error).message || 'Please try again.'}
          </p>
          <button type="button" className="btn btn-outline btn-sm" onClick={() => hierarchyQuery.refetch()}>
            Try again
          </button>
        </div>
      );
    }
    return (
      <div className="card" style={{ padding: '3rem 1rem', textAlign: 'center', color: 'var(--text-secondary)' }}>
        No organizational units yet. Create a department to get started.
      </div>
    );
  }

  // Hide descendants of collapsed nodes (search overrides collapse state).
  const visible = (() => {
    const out: Array<{ node: DepartmentHierarchy; depth: number }> = [];
    const walk = (nodes: DepartmentHierarchy[], depth: number) => {
      for (const n of nodes) {
        if (visibleIds && !visibleIds.has(n.id)) continue;
        out.push({ node: n, depth });
        const isCollapsed = collapsed.has(n.id) && !query;
        if (n.children && n.children.length > 0 && !isCollapsed) {
          walk(n.children, depth + 1);
        }
      }
    };
    walk(tree, 0);
    return out;
  })();

  return (
    <div className="card" style={{ padding: 0, overflow: 'hidden' }}>
      {/* Toolbar */}
      <div
        style={{
          display: 'flex',
          alignItems: 'center',
          gap: '0.75rem',
          padding: '0.875rem 1.25rem',
          borderBottom: '1px solid var(--border-subtle)',
          flexWrap: 'wrap',
        }}
      >
        <div style={{ position: 'relative', flex: 1, minWidth: '200px' }}>
          <Search
            size={14}
            strokeWidth={2.2}
            style={{
              position: 'absolute',
              left: '10px',
              top: '50%',
              transform: 'translateY(-50%)',
              color: 'var(--text-tertiary)',
              pointerEvents: 'none',
            }}
          />
          <input
            className="input"
            style={{ paddingLeft: '2rem', width: '100%' }}
            placeholder="Search departments, teams or sub-teams…"
            value={searchQuery}
            onChange={(e) => setSearchQuery(e.target.value)}
          />
        </div>
        <button type="button" className="btn btn-ghost btn-sm" onClick={expandAll}>
          Expand all
        </button>
        <button type="button" className="btn btn-ghost btn-sm" onClick={collapseAll}>
          Collapse all
        </button>
        {searchQuery && (
          <button type="button" className="btn btn-ghost btn-sm" onClick={() => setSearchQuery('')}>
            Clear
          </button>
        )}
      </div>

      {/* Nodes */}
      <div style={{ padding: '0.75rem 0.5rem 1rem' }}>
        {visible.map(({ node, depth }) => {
          const hasChildren = !!node.children && node.children.length > 0;
          const isCollapsed = collapsed.has(node.id) && !query;
          const lead = node.department_head;

          return (
            <div key={node.id}>
              <div
                className="tree-row"
                style={{ paddingLeft: `${0.75 + depth * 1.25}rem` }}
                onClick={() => onNodeSelect?.(node)}
                role="button"
                tabIndex={0}
                onKeyDown={(e) => {
                  if (e.key === 'Enter') onNodeSelect?.(node);
                }}
              >
                <button
                  type="button"
                  className="tree-toggle"
                  aria-label={isCollapsed ? 'Expand' : 'Collapse'}
                  disabled={!hasChildren}
                  onClick={(e) => {
                    e.stopPropagation();
                    if (hasChildren) toggle(node.id);
                  }}
                >
                  {hasChildren ? (
                    isCollapsed ? (
                      <ChevronRight size={14} strokeWidth={2.2} />
                    ) : (
                      <ChevronDown size={14} strokeWidth={2.2} />
                    )
                  ) : (
                    <span style={{ width: 14, display: 'inline-block' }} />
                  )}
                </button>

                <span className="tree-unit-icon">{unitIcon(node.unit_type)}</span>

                <span className="tree-name">{highlight(node.name)}</span>

                {node.code && <span className="tree-code">{highlight(node.code)}</span>}

                <span
                  className="badge"
                  style={{ textTransform: 'capitalize' }}
                >
                  {node.unit_type}
                </span>

                {node.status === 'archived' && <span className="badge badge-secondary">Archived</span>}

                <span style={{ flex: 1 }} />

                {lead && (
                  <span className="tree-lead" title={`Lead: ${lead.name}`}>
                    <UserRound size={12} strokeWidth={2.2} />
                    {lead.name}
                  </span>
                )}

                {typeof node.employee_count === 'number' && (
                  <span className="tree-count">
                    {node.employee_count} {node.employee_count === 1 ? 'employee' : 'employees'}
                  </span>
                )}

                {(onAddChild || onAssignLead) && (
                  <span className="tree-actions" onClick={(e) => e.stopPropagation()}>
                    {onAssignLead && (
                      <button
                        type="button"
                        className="btn btn-ghost btn-sm"
                        onClick={() => onAssignLead(node)}
                      >
                        Assign lead
                      </button>
                    )}
                    {onAddChild && (
                      <button
                        type="button"
                        className="btn btn-ghost btn-sm"
                        onClick={() => onAddChild(node)}
                      >
                        Add unit
                      </button>
                    )}
                  </span>
                )}
              </div>            </div>
          );
        })}

        {visible.length === 0 && (
          <div
            style={{
              padding: '2rem 1rem',
              textAlign: 'center',
              color: 'var(--text-secondary)',
              fontSize: '0.8125rem',
            }}
          >
            No units match “{searchQuery}”.
          </div>
        )}
      </div>
    </div>
  );
};

export default OrganizationalTree;
